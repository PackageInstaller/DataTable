namespace Plugins.vivoGameSDK.Runtime
{
	public class VivoGameMonitor : MonoBehaviour
	{
		private int _vivoSdkVersion = -1;

		public Camera mainCam;

		private IFrameProcessorDataProvider _dataProvider;

		private Coroutine _eofCo;

		private ScreenOrientation _lastOrientation;

		private bool _processingEnabled;

		private IVivoGameFrameProcessor _frameProcessor;

		public static VivoGameMonitor VgGameMonitor;

		public bool IsFrameProcessorReady => _frameProcessor != null;

		public void ApplyEofState(bool enable)
		{
			_processingEnabled = enable;
			if (enable)
			{
				if (_eofCo == null)
				{
					if (VivoGameBridge.IsVulkan)
					{
						VivoGameBridge.ClearVivoImageViewsCache();
					}
					UnityEngine.Debug.Log("VivoGameDemoLog: UDS: StartCoroutine.");
					_eofCo = StartCoroutine(EndOfFrameCoroutine());
				}
			}
			else if (_eofCo != null)
			{
				UnityEngine.Debug.Log("VivoGameDemoLog: UDS: StopCoroutine.");
				StopCoroutine(_eofCo);
				_eofCo = null;
			}
		}

		public void RegisterDataProvider(IFrameProcessorDataProvider dataProvider)
		{
			_dataProvider = dataProvider;
		}

		public void SetMainCamera(Camera inMainCam)
		{
			mainCam = inMainCam;
		}

		private void Awake()
		{
			UnityEngine.Debug.Log("VivoGameDemoLog: VivoGameMonitor Awake()");
			VivoGameBridge.Init();
			int num = VivoGameBridge.UDS_GetInsertFrameSdkVersion(0);
			int num2 = VivoGameBridge.UDS_IsInsertFrameSupported(0);
			int num3 = VivoGameBridge.UDS_GetSuperResolutionSdkVersion(0);
			int num4 = VivoGameBridge.UDS_IsSuperResolutionSupported(0);
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: memcSdkVersion: {num} memcSupport: {num2}, vsrSdkVersion: {num3} vsrSupport: {num4}");
			bool flag = num > 0;
			bool flag2 = num3 > 0;
			if (!flag && !flag2)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: 插帧超分版本均无效：`memcSdkVersion`={num}, `vsrSdkVersion`={num3}");
				throw new InvalidOperationException("vivoGame 版本检测失败：均无效");
			}
			if (flag & flag2)
			{
				if (num != num3)
				{
					UnityEngine.Debug.LogError($"VivoGameDemoLog: 版本冲突：两个版本不相等，`memcSdkVersion`={num}, `vsrSdkVersion`={num3}");
					throw new InvalidOperationException("vivoGame 版本冲突：请检查环境与依赖一致性");
				}
				_vivoSdkVersion = num;
			}
			else
			{
				_vivoSdkVersion = (flag ? num : num3);
			}
			UnityEngine.Debug.Log("VivoGameDemoLog: VivoGameMonitor with VivoSdkVersion: " + _vivoSdkVersion);
			try
			{
				_frameProcessor = VivoGameFrameProcessorFactory.CreateProcessor(_vivoSdkVersion);
				UnityEngine.Debug.Log("VivoGameDemoLog: Successfully created processor: " + VivoGameFrameProcessorFactory.GetProcessorDescription(_vivoSdkVersion));
			}
			catch (NotSupportedException ex)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: Failed to create processor for SDK version {_vivoSdkVersion}: {ex.Message}");
				throw;
			}
		}

		private void Start()
		{
			RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
		}

		private void LateUpdate()
		{
			if (_processingEnabled && Screen.orientation != _lastOrientation)
			{
				_lastOrientation = Screen.orientation;
				int lastOrientation = (int)_lastOrientation;
				UnityEngine.Debug.Log("VivoGameDemoLog: SetDeviceOrientationUnity with _lastOrientation: " + lastOrientation);
				VivoGameBridge.SetDeviceOrientationUnity((int)_lastOrientation);
			}
		}

		private IEnumerator EndOfFrameCoroutine()
		{
			while (true)
			{
				yield return new WaitForEndOfFrame();
				if ((bool)mainCam)
				{
					_frameProcessor?.ProcessFrame(_dataProvider);
				}
			}
		}

		private void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
		{
			if (_processingEnabled && !(cam != mainCam))
			{
				int scaledPixelWidth = cam.scaledPixelWidth;
				int scaledPixelHeight = cam.scaledPixelHeight;
				_frameProcessor?.CheckFrameProcessorResolution(scaledPixelWidth, scaledPixelHeight, Screen.width, Screen.height);
			}
		}

		private void OnDestroy()
		{
			RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			if (_frameProcessor is VivoGameFrameProcessorBase vivoGameFrameProcessorBase)
			{
				vivoGameFrameProcessorBase.ReleaseResources();
			}
		}

		public static VivoGameMonitor CreateGlobalGameMonitor()
		{
			if (VgGameMonitor == null)
			{
				GameObject gameObject = new GameObject("VivoGameMonitor");
				VgGameMonitor = gameObject.AddComponent<VivoGameMonitor>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return VgGameMonitor;
		}
	}
}
