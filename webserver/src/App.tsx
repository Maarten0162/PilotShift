
import { useEffect, useRef, useState } from 'react'
import heroImg from './assets/hero.png'
import reactLogo from './assets/react.svg'
import viteLogo from './assets/vite.svg'
import './App.css'

import {
  FilesetResolver,
  HandLandmarker,
  type NormalizedLandmark
} from '@mediapipe/tasks-vision'

function App() {
  
  //websocket
  const socketRef = useRef<WebSocket | null>(null)


  //tracking
  const videoRef = useRef<HTMLVideoElement>(null)
  const streamRef = useRef<MediaStream | null>(null)
  const handLandmarkerRef = useRef<HandLandmarker | null>(null)
  const canvasRef = useRef<HTMLCanvasElement>(null)
  const contextRef = useRef<CanvasRenderingContext2D | null>(null)
  const neutralAngleRef = useRef<number | null>(null)
  const latestAngleRef = useRef<number | null>(null)
  const neutralPitchRef = useRef<number | null>(null)
  const latestPitchRef = useRef<number | null>(null)
  const [countdown, setCountdown] = useState<number | null>(null)
  const countdownIntervalRef = useRef<number | null>(null)
  const [roll, setRoll] = useState(0)
  
  const [mirrorCamera, setMirrorCamera] = useState(() => {
    const savedPreference = localStorage.getItem('mirrorCamera')

    return savedPreference === null
      ? true
      : savedPreference === 'true'
  })

  function calibrateYoke() {
    const currentAngle = latestAngleRef.current
    const currentPitch = latestPitchRef.current

    neutralPitchRef.current = currentPitch
    neutralAngleRef.current = currentAngle

    console.log('Yoke calibrated!')
  }

  function startCalibration() {
    if (countdownIntervalRef.current !== null) return

    let remaining = 3
    setCountdown(remaining)

    countdownIntervalRef.current = window.setInterval(() => {
      remaining--

      if (remaining > 0) {
        setCountdown(remaining)
      } else {
        window.clearInterval(countdownIntervalRef.current!)
        countdownIntervalRef.current = null

        calibrateYoke()
        setCountdown(null)
      }
    }, 1000)
  }

  useEffect(() => {
  const socket = new WebSocket('ws://localhost:8080/yoke')

  socketRef.current = socket

  socket.onopen = () => {
    console.log('Connected to Unity!')
    socket.send('Hello from React!')
  }
  socket.onclose = () => {
    console.log('Disconnected from Unity')
  }

  socket.onerror = (error) => {
    console.error('WebSocket error:', error)
  }

  return () => {
    socket.close()
    socketRef.current = null
  }
}, [])

  useEffect(() => {
  localStorage.setItem('mirrorCamera', String(mirrorCamera))
}, [mirrorCamera])

  useEffect(() => {
    let active = true
    let animationFrameId = 0
    let frameCount = 0
    let lastVideoTime = -1

    async function startCamera() {
      try {
        const cameraStream = await navigator.mediaDevices.getUserMedia({
          video: {
            width: { ideal: 640 },
            height: { ideal: 480 },
            frameRate: { ideal: 60 }
          },
          audio: false
        })

        if (!active) {
          cameraStream.getTracks().forEach(track => track.stop())
          return
        }
        console.log(
          'Camera settings:',
          cameraStream.getVideoTracks()[0].getSettings()
        )
        streamRef.current = cameraStream

        if (videoRef.current) {
          videoRef.current.srcObject = cameraStream

          await new Promise<void>((resolve) => {
            videoRef.current!.onloadeddata = () => resolve()
          })
        }
      } catch (error) {
        console.error('Failed to access camera:', error)
      }
    }

    async function initializeMediaPipe() {
      try {
        const vision = await FilesetResolver.forVisionTasks(
          'https://cdn.jsdelivr.net/npm/@mediapipe/tasks-vision/wasm'
        )

        const handLandmarker = await HandLandmarker.createFromOptions(
          vision,
          {
            baseOptions: {
              modelAssetPath:
                'https://storage.googleapis.com/mediapipe-models/hand_landmarker/hand_landmarker/float16/1/hand_landmarker.task',
              delegate: 'GPU'
            },
            runningMode: 'VIDEO',
            numHands: 2,
            minHandDetectionConfidence: 0.4,
            minHandPresenceConfidence: 0.4,
            minTrackingConfidence: 0.4
          }
        )

        if (!active) {
          handLandmarker.close()
          return
        }

        handLandmarkerRef.current = handLandmarker
      } catch (error) {
        console.error('Failed to initialize hand tracker:', error)
      }
    }

    function detectHands() {
      if (!active) return

      const video = videoRef.current
      const handLandmarker = handLandmarkerRef.current

      // only run detection when the camera has delivered a new frame
      if (video && handLandmarker && video.readyState >= 2 && video.currentTime !== lastVideoTime) {
        lastVideoTime = video.currentTime
        const startTime = performance.now()

        const results = handLandmarker.detectForVideo(
          video,
          performance.now()
        )

        const processingTime = performance.now() - startTime

        frameCount++

        if (frameCount % 60 === 0) {
          console.log('Detection time:', processingTime.toFixed(1), 'ms')
        }

        // console.log('Detected hands:', results.landmarks.length)
        // console.log('Landmarks:', results.landmarks)
        // console.log('Handedness:', results.handedness)

        let leftFinger: NormalizedLandmark | null = null
        let rightFinger: NormalizedLandmark | null = null

        let leftWrist: NormalizedLandmark | null = null
        let leftKnuckle: NormalizedLandmark | null = null

        let rightWrist: NormalizedLandmark | null = null
        let rightKnuckle: NormalizedLandmark | null = null
        

        for (let i = 0; i < results.handedness.length; i++) {
          const handedness = results.handedness[i][0].categoryName
          const hand = results.landmarks[i]
          const middleFinger = hand[10]
          

          if (handedness === 'Left') {
            leftFinger = middleFinger
            leftWrist = hand[0]
            leftKnuckle = hand[9]
          } else if (handedness === 'Right') {
            rightFinger = middleFinger
            rightWrist = hand[0]
            rightKnuckle = hand[9]
          }
        }

        if (leftFinger && rightFinger) {
          if (leftWrist && leftKnuckle && rightWrist && rightKnuckle) {

            const leftVector = {
              x: leftKnuckle.x - leftWrist.x,
              y: leftKnuckle.y - leftWrist.y,
              z: leftKnuckle.z - leftWrist.z
            }

            const rightVector = {
              x: rightKnuckle.x - rightWrist.x,
              y: rightKnuckle.y - rightWrist.y,
              z: rightKnuckle.z - rightWrist.z
            }

            const averageY = (leftVector.y + rightVector.y) / 2;

            latestPitchRef.current = averageY
          }

          const midX = (leftFinger.x + rightFinger.x) / 2 
          const midY = (leftFinger.y + rightFinger.y) / 2

          const dx = rightFinger.x - leftFinger.x
          const dy = rightFinger.y - leftFinger.y
          const angle = Math.atan2(dy, -dx)

          latestAngleRef.current = angle

          const canvas = canvasRef.current
          const ctx = contextRef.current


          let relativeAngleDegrees: number | null = null
          let roll = 0
          let pitch = 0

          if (neutralAngleRef.current !== null) {
            const relativeAngle = angle - neutralAngleRef.current
            relativeAngleDegrees = relativeAngle * (180 / Math.PI)
          }

          if (relativeAngleDegrees !== null) {
            const maxRollAngle = 30

            roll = Math.max(
              -1,
              Math.min(1, relativeAngleDegrees / maxRollAngle)
            )
            setRoll(roll)
          }

          if (neutralPitchRef.current !== null && latestPitchRef.current !== null) {

            const relativePitch =
              latestPitchRef.current - neutralPitchRef.current

            const maxPitchUp = 0.04
            const maxPitchDown = 0.08

            if (relativePitch < 0) {
              pitch = Math.max(-1, relativePitch / maxPitchUp)
            } else {
              pitch = Math.min(1, relativePitch / maxPitchDown)
            }
          }
          
          if (socketRef.current?.readyState === WebSocket.OPEN) {
            socketRef.current.send(JSON.stringify({
              roll: roll,
              pitch: pitch,
              time: Date.now()
            }))
          }

          if (canvas && ctx) {
            // Clear the previous frame
            ctx.clearRect(0, 0, canvas.width, canvas.height)

            // Convert normalized coordinates (0-1) into canvas pixels
            const leftX = leftFinger.x * canvas.width
            const leftY = leftFinger.y * canvas.height

            const rightX = rightFinger.x * canvas.width
            const rightY = rightFinger.y * canvas.height

            // Draw a line between both wrists
            ctx.beginPath()
            ctx.moveTo(leftX, leftY)
            ctx.lineTo(rightX, rightY)
            ctx.strokeStyle = 'lime'
            ctx.lineWidth = 3
            ctx.stroke()

            // Draw wrist markers
            ctx.fillStyle = 'red'

            ctx.beginPath()
            ctx.arc(leftX, leftY, 8, 0, Math.PI * 2)
            ctx.fill()

            ctx.beginPath()
            ctx.arc(rightX, rightY, 8, 0, Math.PI * 2)
            ctx.fill()

            // Draw midpoint
            ctx.fillStyle = 'yellow'
            ctx.beginPath()
            ctx.arc(midX * canvas.width, midY * canvas.height, 6, 0, Math.PI * 2)
            ctx.fill()
          }
        }
        else {
          latestAngleRef.current = null
          latestPitchRef.current = null
          setRoll(0)
        }
      }

      animationFrameId = requestAnimationFrame(detectHands)
    }

    async function initialize() {
      await Promise.all([
        startCamera(),
        initializeMediaPipe()
      ])

      if (!active) return

      detectHands()
    }



    initialize()

    if (canvasRef.current) {
      contextRef.current = canvasRef.current.getContext('2d')
    }
    return () => {
      active = false

      cancelAnimationFrame(animationFrameId)

      if (streamRef.current) {
        streamRef.current.getTracks().forEach(track => track.stop())
        streamRef.current = null
      }

      if (videoRef.current) {
        videoRef.current.srcObject = null
      }

      if (handLandmarkerRef.current) {
        handLandmarkerRef.current.close()
        handLandmarkerRef.current = null
      }

      if (countdownIntervalRef.current !== null) {
        window.clearInterval(countdownIntervalRef.current)
      }
    }
  }, [])

  return (
    <>
      <section id="center">
        <div className="hero">
          <img src={heroImg} className="base" width="170" height="179" alt="" />
          <img src={reactLogo} className="framework" alt="React logo" />
          <img src={viteLogo} className="vite" alt="Vite logo" />
        </div>

        <div>
          <h1>Video feed \/</h1>
          <div
              className="camera-container"
              style={{
                transform: mirrorCamera ? 'scaleX(-1)' : 'none'
              }}
            >
            <video ref={videoRef} autoPlay playsInline muted />

            <canvas
              ref={canvasRef}
              width={640}
              height={480}
            />
          </div>
        </div>
        <label>
        <input
          type="checkbox"
          checked={mirrorCamera}
          onChange={(event) => setMirrorCamera(event.target.checked)}
        />
        Mirror camera
      </label>
        <button
          onClick={startCalibration}
          disabled={countdown !== null}
        >
          {countdown !== null
            ? `Calibrating in ${countdown}...`
            : 'Calibrate Yoke'}
        </button>

        <div className="roll-meter">
          <h3>Roll: {roll.toFixed(2)}</h3>

          <div className="roll-track">
            <div className="roll-center" />

            <div
              className="roll-indicator"
              style={{
                left: `${((roll + 1) / 2) * 100}%`
              }}
            />
          </div>

          <div className="roll-labels">
            <span>-1.0</span>
            <span>0</span>
            <span>+1.0</span>
          </div>
        </div>
      </section>
    </>
  )
}

export default App
