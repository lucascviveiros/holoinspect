using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine.Windows.WebCam;

public class VideoCaptureExample : MonoBehaviour
{
    [SerializeField]
    private bool PhotoOrVideoCapture;

    [SerializeField]
    private TextMeshProUGUI textCameraRes;

    [SerializeField]
    private TextMeshProUGUI textCameraFrameRate;
    [SerializeField]
    private TextMeshProUGUI textSavedPath;

    static readonly float MaxRecordingTime = 15.0f;

    UnityEngine.Windows.WebCam.VideoCapture m_VideoCapture = null;
    float m_stopRecordingTimer = float.MaxValue;

    public RawImage rawTexture;

    void Start()
    {
        StartVideoCaptureTest();
    }

    void Update()
    {
        if (m_VideoCapture == null || !m_VideoCapture.IsRecording)
        {
            return;
        }

        if (Time.time > m_stopRecordingTimer)
        {
            m_VideoCapture.StopRecordingAsync(OnStoppedRecordingVideo);
            m_stopRecordingTimer = float.MaxValue; // Evitar chamadas m�ltiplas
        }
    }

    void StartVideoCaptureTest()
    {
        Resolution cameraResolution = UnityEngine.Windows.WebCam.VideoCapture.SupportedResolutions
            .OrderByDescending((res) => res.width * res.height)
            .First();
        Debug.Log(cameraResolution);

        textCameraRes.text = cameraResolution.ToString();

        Debug.Log($"Selected resolution: {cameraResolution.width}x{cameraResolution.height}");

        float cameraFramerate = UnityEngine.Windows.WebCam.VideoCapture
            .GetSupportedFrameRatesForResolution(cameraResolution)
            .OrderByDescending((fps) => fps).First();

        textCameraFrameRate.text = cameraFramerate.ToString();

        Debug.Log(cameraFramerate);
        Debug.Log($"Selected frame rate: {cameraFramerate}");

        UnityEngine.Windows.WebCam.VideoCapture.CreateAsync(false, delegate (UnityEngine.Windows.WebCam.VideoCapture videoCapture)
        {
            if (videoCapture != null)
            {
                m_VideoCapture = videoCapture;
                Debug.Log("Created VideoCapture Instance!");

                UnityEngine.Windows.WebCam.CameraParameters cameraParameters = new UnityEngine.Windows.WebCam.CameraParameters();
                cameraParameters.hologramOpacity = 0.0f;
                cameraParameters.frameRate = cameraFramerate;
                cameraParameters.cameraResolutionWidth = cameraResolution.width;
                cameraParameters.cameraResolutionHeight = cameraResolution.height;
                cameraParameters.pixelFormat = UnityEngine.Windows.WebCam.CapturePixelFormat.BGRA32;

                m_VideoCapture.StartVideoModeAsync(cameraParameters,
                                                   UnityEngine.Windows.WebCam.VideoCapture.AudioState.None,
                                                   OnStartedVideoCaptureMode);
            }
            else
            {
                Debug.LogError("Failed to create VideoCapture Instance!");
            }
        });
    }

    void OnStartedVideoCaptureMode(UnityEngine.Windows.WebCam.VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            if (!PhotoOrVideoCapture) //photo capture
            {
                Debug.Log("<color=green>Started Video Capture Mode!</color>");
                string timeStamp = Time.time.ToString().Replace(".", "").Replace(":", "");
                string filename = string.Format("TestVideo_{0}.mp4", timeStamp);
                string filepath = System.IO.Path.Combine(Application.persistentDataPath, filename);
                filepath = filepath.Replace("/", @"\");
                Debug.Log($"Recording to: {filepath}");

                textSavedPath.text = filepath;

                m_VideoCapture.StartRecordingAsync(filepath, OnStartedRecordingVideo);

                StartCoroutine(CaptureFramesForStreaming());
            }
            else
            {
                string filename = string.Format("MyVideo_{0}.mp4", Time.time);
                string filepath = System.IO.Path.Combine(Application.persistentDataPath, filename);

                m_VideoCapture.StartRecordingAsync(filepath, OnStartedRecordingVideo);
            }
        }
        else
        {
            Debug.LogError("Failed to start video capture mode!");
        }
    }

    IEnumerator CaptureFramesForStreaming()
    {
        while (m_VideoCapture != null && m_VideoCapture.IsRecording)
        {
            yield return new WaitForEndOfFrame();

            // Capture frame
            Texture2D frameTexture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            frameTexture.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            frameTexture.Apply();

            Debug.Log("Frame capturado: " + frameTexture.width + "x" + frameTexture.height);

            // Atualiza a textura do RawImage
            rawTexture.texture = frameTexture;

            yield return new WaitForSeconds(1.0f / 30.0f); // Ajuste a taxa de quadros conforme necess�rio
        }
    }

    void OnStartedRecordingVideo(UnityEngine.Windows.WebCam.VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            Debug.Log("Started Recording Video!");
            m_stopRecordingTimer = Time.time + MaxRecordingTime;
        }
        else
        {
            Debug.LogError("Failed to start recording video!");
        }
    }

    void OnStoppedRecordingVideo(UnityEngine.Windows.WebCam.VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            Debug.Log("<color=red>Stopped Recording Video!</color>");
            m_VideoCapture.StopVideoModeAsync(OnStoppedVideoCaptureMode);
        }
        else
        {
            Debug.LogError("Failed to stop recording video!");
        }
    }

    void OnStoppedVideoCaptureMode(VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            m_VideoCapture.Dispose();
            m_VideoCapture = null;
            Debug.Log("Stopped Video Capture Mode!");
        }
        else
        {
            Debug.LogError("Failed to stop video capture mode!");
        }
    }
}
