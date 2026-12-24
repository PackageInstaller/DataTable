namespace VivoSdkAsset
{
	public class VivoGameSdkApp : AppSettings6
	{
		private enum FrameProcessorMode
		{
			None = -1,
			SR = 0,
			SRFI = 2
		}

		private bool _sdkInitialized;

		private bool _runtimeAllowed;

		private bool _runtimeActivationFailed;

		private bool _pluginEnableCached;

		private bool _systemEnable;

		private bool _sdkEnable = true;

		private int _playerFPS = 30;

		private const string kProp_PluginOn = "_VG_PLUGIN_ON";

		private const string kKw_PluginOn = "VG_PLUGIN_ON";

		private FrameProcessorMode _frameProcessorModeCached = FrameProcessorMode.None;

		private bool _frameProcessorModeApplied;

		private bool _runtimeSettingsCaptured;

		private int _originalScreenWidth;

		private int _originalScreenHeight;

		private FullScreenMode _originalFullScreenMode;

		private AntialiasingMode _originalAntialiasing;

		private UniversalAdditionalCameraData _runtimeCameraData;

		private bool _originalSeparateUIEnabled;

		private Coroutine _clearRuntimeSnapshotCoroutine;

		private Canvas _uiCanvas;

		private Coroutine _renderModeCoroutine;

		private bool _isRenderModeSwitching;

		private bool _pendingEnableState;

		private bool _hasPendingRequest;

		private static GlobalKeyword s_DisableTaaKeyword;

		private static bool s_DisableTaaKeywordInited;

		private bool _vsrEnable;

		private bool _memcEnable;

		private bool _motionBlurState;

		private bool _is2dScene;

		[FormerlySerializedAs("UICamera")]
		public Camera uiCamera;

		private readonly StringBuilder _udsRecvBuffer = new StringBuilder(4096);

		public bool pluginEnable
		{
			get
			{
				if (_sdkInitialized && _runtimeAllowed && _sdkEnable && _systemEnable)
				{
					return !_runtimeActivationFailed;
				}
				return false;
			}
		}

		public int PlayerFPS
		{
			get
			{
				return _playerFPS;
			}
			set
			{
				if (_playerFPS != value)
				{
					_playerFPS = value;
				}
			}
		}

		public bool vsrEnable
		{
			get
			{
				return _vsrEnable;
			}
			set
			{
				if (_vsrEnable != value)
				{
					_vsrEnable = value;
					RecomputePluginEnable();
				}
			}
		}

		public bool memcEnable
		{
			get
			{
				return _memcEnable;
			}
			set
			{
				if (_memcEnable != value)
				{
					_memcEnable = value;
					RecomputePluginEnable();
				}
			}
		}

		public bool InterOrVsrRendering
		{
			get
			{
				if (AppSettings6.MainCamera == null)
				{
					return false;
				}
				return true;
			}
		}

		public event Action<bool> OnPluginEnableChanged;

		public event Action<bool> OnSdkEnableResolved;

		private void SetVivoGamePluginOnKeyWord(bool b)
		{
			Shader.SetGlobalInt("_VG_PLUGIN_ON", b ? 1 : 0);
			if (b)
			{
				Shader.EnableKeyword("VG_PLUGIN_ON");
			}
			else
			{
				Shader.DisableKeyword("VG_PLUGIN_ON");
			}
		}

		public void SetRuntimeAllowed(bool allowed)
		{
			if (_runtimeAllowed != allowed)
			{
				_runtimeAllowed = allowed;
				if (_runtimeAllowed && _sdkInitialized)
				{
					_vsrEnable = false;
					_memcEnable = false;
					RecomputePluginEnable();
					QuerySystemSwitchState();
				}
				else
				{
					RecomputePluginEnable();
				}
			}
		}

		public bool NotifySdkInitialized()
		{
			if (_sdkInitialized)
			{
				return true;
			}
			VivoGameMonitor newMonitor = VivoGameSdkEntry.newMonitor;
			if (newMonitor == null || !newMonitor.IsFrameProcessorReady)
			{
				UnityEngine.Debug.LogError("VivoGameDemoLog: SDK initialized without a valid frame processor.");
				return false;
			}
			_sdkInitialized = true;
			RecomputePluginEnable();
			QuerySystemSwitchState();
			return true;
		}

		private static void QuerySystemSwitchState()
		{
			int num = VivoGameBridge.UDS_GetInsertFrameSwitchState(0);
			int num2 = VivoGameBridge.UDS_GetSuperResolutionSwitchState(0);
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: Query switch state memcRet={num}, vsrRet={num2}");
		}

		private void RecomputePluginEnable()
		{
			_systemEnable = _vsrEnable;
			if (!_runtimeAllowed || !_systemEnable || !_sdkEnable)
			{
				_runtimeActivationFailed = false;
			}
			bool flag = pluginEnable;
			bool flag2 = flag;
			bool effectiveMemc = flag && _memcEnable;
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: Recompute sdkInitialized={_sdkInitialized}, runtimeAllowed={_runtimeAllowed}, sdkEnable={_sdkEnable}, vsr={_vsrEnable}, memc={_memcEnable}, active={flag}");
			if (flag && !_pluginEnableCached && !TryActivateVivoRuntime())
			{
				_runtimeActivationFailed = true;
				flag = false;
				flag2 = false;
				effectiveMemc = false;
				UnityEngine.Debug.LogError("VivoGameDemoLog: Failed to apply Vivo runtime settings; keep plugin inactive.");
			}
			try
			{
				UpdateFrameProcessorMode(flag2, effectiveMemc);
				SetVivoGameDisableTaaKeyWord(flag2);
				UpdatePluginEnabled(flag);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: Failed to switch Vivo runtime state: {arg}");
				_runtimeActivationFailed = flag;
				TryRollbackFrameProcessorMode();
				TryStopFrameSubmission();
				SetVivoGamePluginOnKeyWord(b: false);
				SetVivoGameDisableTaaKeyWord(disableTaa: false);
				try
				{
					RestoreVivoRuntimeSettings();
				}
				catch (Exception arg2)
				{
					UnityEngine.Debug.LogError($"VivoGameDemoLog: Failed to restore Vivo runtime settings: {arg2}");
				}
				_pluginEnableCached = false;
			}
		}

		private void TryRollbackFrameProcessorMode()
		{
			try
			{
				VivoGameBridge.SetFrameProcessorMode(-1);
				_frameProcessorModeCached = FrameProcessorMode.None;
				_frameProcessorModeApplied = true;
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: Failed to reset frame processor mode: {arg}");
			}
		}

		private void TryStopFrameSubmission()
		{
			try
			{
				OnPluginEnableChanged?.Invoke(obj: false);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: Failed to stop frame submission: {arg}");
			}
		}

		public void NotifySdkStateChanged(bool enable)
		{
			if (_sdkEnable != enable)
			{
				_sdkEnable = enable;
				RecomputePluginEnable();
			}
		}

		private void UpdatePluginEnabled(bool localPluginEnabled)
		{
			if (_pluginEnableCached != localPluginEnabled)
			{
				if (localPluginEnabled)
				{
					SetVivoGamePluginOnKeyWord(b: true);
					OnPluginEnableChanged?.Invoke(obj: true);
				}
				else
				{
					OnPluginEnableChanged?.Invoke(obj: false);
					SetVivoGamePluginOnKeyWord(b: false);
					RestoreVivoRuntimeSettings();
				}
				_pluginEnableCached = localPluginEnabled;
			}
		}

		private bool TryActivateVivoRuntime()
		{
			if (!VivoGameSdkLauncher.ApplyProjectGraphicsOverride(enabled: true))
			{
				return false;
			}
			try
			{
				if (ApplyVivoRuntimeSettings())
				{
					return true;
				}
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: Failed to activate Vivo runtime: {arg}");
			}
			RestoreVivoRuntimeSettings();
			return false;
		}

		private bool ApplyVivoRuntimeSettings()
		{
			if (_clearRuntimeSnapshotCoroutine != null)
			{
				StopCoroutine(_clearRuntimeSnapshotCoroutine);
				_clearRuntimeSnapshotCoroutine = null;
			}
			if (!_runtimeSettingsCaptured)
			{
				_originalScreenWidth = Screen.width;
				_originalScreenHeight = Screen.height;
				_originalFullScreenMode = Screen.fullScreenMode;
				_originalSeparateUIEnabled = VivoGameSdkLauncher.GetSeparateUIRuntimeEnabled();
				_runtimeCameraData = ((AppSettings6.MainCamera != null) ? AppSettings6.MainCamera.GetUniversalAdditionalCameraData() : null);
				if (_runtimeCameraData != null)
				{
					_originalAntialiasing = _runtimeCameraData.antialiasing;
				}
				_runtimeSettingsCaptured = true;
			}
			if (!VivoGameSdkLauncher.SetSeparateUIRuntimeEnabled(enabled: true))
			{
				return false;
			}
			if (_runtimeCameraData != null)
			{
				_runtimeCameraData.antialiasing = AntialiasingMode.TemporalAntiAliasing;
				_runtimeCameraData.resetHistory = true;
			}
			VivoGameSdkLauncher.ApplySrInputGearResolution();
			VivoGameBridge.SetGameScreenMode(0);
			return true;
		}

		private void RestoreVivoRuntimeSettings()
		{
			if (!_runtimeSettingsCaptured)
			{
				if (!VivoGameSdkLauncher.ApplyProjectGraphicsOverride(enabled: false))
				{
					UnityEngine.Debug.LogError("VivoGameDemoLog: Failed to restore project graphics settings.");
				}
				return;
			}
			VivoGameSdkLauncher.SetSeparateUIRuntimeEnabled(_originalSeparateUIEnabled);
			Screen.SetResolution(_originalScreenWidth, _originalScreenHeight, _originalFullScreenMode);
			if (_runtimeCameraData != null)
			{
				_runtimeCameraData.antialiasing = _originalAntialiasing;
				_runtimeCameraData.resetHistory = true;
			}
			SetRenderTextureRes(_originalScreenWidth, _originalScreenHeight, _originalScreenWidth, _originalScreenHeight);
			if (_clearRuntimeSnapshotCoroutine != null)
			{
				StopCoroutine(_clearRuntimeSnapshotCoroutine);
			}
			_clearRuntimeSnapshotCoroutine = StartCoroutine(ClearRuntimeSnapshotAfterRestore());
		}

		private IEnumerator ClearRuntimeSnapshotAfterRestore()
		{
			for (int frame = 0; frame < 10; frame++)
			{
				yield return null;
				if (pluginEnable)
				{
					_clearRuntimeSnapshotCoroutine = null;
					yield break;
				}
				if (Screen.width == _originalScreenWidth && Screen.height == _originalScreenHeight)
				{
					break;
				}
			}
			if (!pluginEnable)
			{
				bool projectSettingsRestored = false;
				for (int frame = 0; frame < 10; frame++)
				{
					if (pluginEnable)
					{
						_clearRuntimeSnapshotCoroutine = null;
						yield break;
					}
					projectSettingsRestored = VivoGameSdkLauncher.ApplyProjectGraphicsOverride(enabled: false);
					if (projectSettingsRestored)
					{
						break;
					}
					yield return null;
				}
				if (projectSettingsRestored)
				{
					_runtimeSettingsCaptured = false;
					_runtimeCameraData = null;
				}
				else
				{
					UnityEngine.Debug.LogError("VivoGameDemoLog: Failed to restore project graphics settings.");
				}
			}
			_clearRuntimeSnapshotCoroutine = null;
		}

		private void SetUICameraRenderTexture(bool enable)
		{
			if (uiCamera == null)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: UDS: uiCamera not available for render target switch");
				return;
			}
			if (_uiCanvas == null)
			{
				_uiCanvas = GameObject.Find("YIUICanvas")?.GetComponent<Canvas>();
				if (_uiCanvas == null)
				{
					Canvas[] array = Resources.FindObjectsOfTypeAll<Canvas>();
					foreach (Canvas canvas in array)
					{
						if (canvas.name == "YIUICanvas")
						{
							_uiCanvas = canvas;
							break;
						}
					}
				}
			}
			if (_uiCanvas == null)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: UDS: UI Canvas not found");
				return;
			}
			_pendingEnableState = enable;
			_hasPendingRequest = true;
		}

		private void LateUpdate()
		{
			if (_hasPendingRequest && !_isRenderModeSwitching)
			{
				_hasPendingRequest = false;
				bool pendingEnableState = _pendingEnableState;
				if (_renderModeCoroutine != null)
				{
					StopCoroutine(_renderModeCoroutine);
				}
				_renderModeCoroutine = StartCoroutine(SetUICameraRenderTextureCoroutine(pendingEnableState));
			}
		}

		private IEnumerator SetUICameraRenderTextureCoroutine(bool enable)
		{
			_isRenderModeSwitching = true;
			yield return null;
			if (enable)
			{
				if (!uiCamera.targetTexture)
				{
					RenderTexture renderTexture = new RenderTexture(new RenderTextureDescriptor(AppSettings6.UIRTToSwapWidth, AppSettings6.UIRTToSwapHeight, VivoGameBridge.IsVulkan ? GraphicsFormat.R8G8B8A8_SRGB : GraphicsFormat.R8G8B8A8_UNorm, 0));
					renderTexture.Create();
					uiCamera.targetTexture = renderTexture;
					UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: targetTexture created ({AppSettings6.UIRTToSwapWidth}x{AppSettings6.UIRTToSwapHeight})");
				}
				if (!uiCamera.enabled)
				{
					uiCamera.enabled = true;
					UnityEngine.Debug.Log("VivoGameDemoLog: UDS: UICamera enabled");
				}
				if (_uiCanvas.renderMode != RenderMode.ScreenSpaceCamera)
				{
					_uiCanvas.renderMode = RenderMode.ScreenSpaceCamera;
					_uiCanvas.worldCamera = uiCamera;
					UnityEngine.Debug.Log("VivoGameDemoLog: UDS: Canvas set to ScreenSpace-Camera");
				}
			}
			else
			{
				if (_uiCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
				{
					_uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
					UnityEngine.Debug.Log("VivoGameDemoLog: UDS: Canvas set to ScreenSpace-Overlay");
				}
				yield return null;
				if ((bool)uiCamera.targetTexture)
				{
					uiCamera.targetTexture.Release();
					uiCamera.targetTexture = null;
					UnityEngine.Debug.Log("VivoGameDemoLog: UDS: targetTexture released");
				}
			}
			yield return new WaitForEndOfFrame();
			_isRenderModeSwitching = false;
			_renderModeCoroutine = null;
		}

		private static GlobalKeyword GetDisableTaaKeyword()
		{
			if (!s_DisableTaaKeywordInited)
			{
				s_DisableTaaKeyword = GlobalKeyword.Create("VG_DISABLE_TAA");
				s_DisableTaaKeywordInited = true;
			}
			return s_DisableTaaKeyword;
		}

		private void UpdateFrameProcessorMode(bool effectiveVsr, bool effectiveMemc)
		{
			FrameProcessorMode frameProcessorMode = ((!effectiveVsr) ? FrameProcessorMode.None : (effectiveMemc ? FrameProcessorMode.SRFI : FrameProcessorMode.SR));
			if ((_frameProcessorModeApplied || frameProcessorMode != FrameProcessorMode.None) && (!_frameProcessorModeApplied || _frameProcessorModeCached != frameProcessorMode))
			{
				UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: Set FrameProcessorMode To {frameProcessorMode} ({(int)frameProcessorMode})");
				VivoGameBridge.SetFrameProcessorMode((int)frameProcessorMode);
				_frameProcessorModeCached = frameProcessorMode;
				_frameProcessorModeApplied = true;
			}
		}

		private static void SetVivoGameDisableTaaKeyWord(bool disableTaa)
		{
			Shader.SetKeyword(GetDisableTaaKeyword(), disableTaa);
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: Set FrameProcessorMode disableTaa: {disableTaa}");
		}

		public void MotionBlurState(bool state)
		{
			_motionBlurState = state;
		}

		public void Is2DScene(bool state)
		{
			_is2dScene = state;
		}

		public void SetRenderTextureRes(int gameResolutionW, int gameResolutionH, int uiRTToSwapWidth, int uiRTToSwapHeight)
		{
			UnityEngine.Debug.LogWarningFormat("VivoGameDemoLog: SetRenderTextureRes:gameResolutionW {0};gameResolutionH {1}", gameResolutionW, gameResolutionH);
			AppSettings6.GGameResolutionW = gameResolutionW;
			AppSettings6.GGameResolutionH = gameResolutionH;
			AppSettings6.UIRTToSwapWidth = uiRTToSwapWidth;
			AppSettings6.UIRTToSwapHeight = uiRTToSwapHeight;
		}

		public bool SetMainCamera(Camera mainCam)
		{
			if (mainCam == null)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: [VivoGameSdkApp] SetMainCamera called with null.");
				return false;
			}
			if (AppSettings6.MainCamera == mainCam)
			{
				return true;
			}
			VivoGameMonitor newMonitor = VivoGameSdkEntry.newMonitor;
			if (newMonitor == null)
			{
				UnityEngine.Debug.LogError("VivoGameDemoLog: [VivoGameSdkApp] GameMonitor is null – cannot bind camera.");
				return false;
			}
			AppSettings6.MainCamera = mainCam;
			newMonitor.SetMainCamera(mainCam);
			return true;
		}

		public void SetUICamera(Camera uiCam)
		{
			if (uiCam != null)
			{
				uiCamera = uiCam;
			}
		}

		public void InitSDKAppSetting()
		{
			if (AppSettings6.MainCamera == null)
			{
				AppSettings6.MainCamera = Camera.main;
			}
			TryInitUICameraRT("UICamera");
		}

		private void TryInitUICameraRT(string uiTag)
		{
			if (uiCamera == null)
			{
				Camera[] allCameras = Camera.allCameras;
				foreach (Camera camera in allCameras)
				{
					if (camera != null && camera.CompareTag(uiTag))
					{
						uiCamera = camera;
						break;
					}
				}
			}
			if ((bool)uiCamera)
			{
				UnityEngine.Debug.Log("VivoGameDemoLog: TryInitUICameraRT: UICamera cached, targetTexture deferred.");
			}
		}

		private void Start()
		{
			UnityEngine.Debug.Log("VivoGameDemoLog: VivoGameSdkApp Start()");
			RecomputePluginEnable();
		}

		private void Update()
		{
			GetUDSMsgLoop();
		}

		private static List<string> SplitConcatenatedJson(string input, out string leftover)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(input))
			{
				leftover = string.Empty;
				return list;
			}
			int num = 0;
			int num2 = -1;
			int startIndex = 0;
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < input.Length; i++)
			{
				char c = input[i];
				if (flag)
				{
					if (flag2)
					{
						flag2 = false;
						continue;
					}
					switch (c)
					{
					case '\\':
						flag2 = true;
						break;
					case '"':
						flag = false;
						break;
					}
					continue;
				}
				switch (c)
				{
				case '"':
					flag = true;
					break;
				case '{':
					if (num == 0)
					{
						num2 = i;
					}
					num++;
					break;
				case '}':
					num--;
					if (num == 0 && num2 >= 0)
					{
						int length = i - num2 + 1;
						list.Add(input.Substring(num2, length));
						startIndex = i + 1;
						num2 = -1;
					}
					break;
				}
			}
			if (num == 0)
			{
				leftover = input.Substring(startIndex).TrimStart();
			}
			else
			{
				leftover = input.Substring((num2 >= 0) ? num2 : input.Length);
			}
			return list;
		}

		private void GetUDSMsgLoop()
		{
			while (true)
			{
				IntPtr intPtr = VivoGameBridge.UDSConn_GetReceivedCommand();
				if (intPtr == IntPtr.Zero)
				{
					break;
				}
				string value = Marshal.PtrToStringUTF8(intPtr);
				if (string.IsNullOrEmpty(value))
				{
					break;
				}
				_udsRecvBuffer.Append(value);
				List<string> list = SplitConcatenatedJson(_udsRecvBuffer.ToString(), out var leftover);
				_udsRecvBuffer.Length = 0;
				_udsRecvBuffer.Append(leftover);
				foreach (string item in list)
				{
					ProcessUDSMsg(item);
				}
			}
		}

		private void ProcessUDSMsg(string msg)
		{
			if (string.IsNullOrEmpty(msg))
			{
				return;
			}
			try
			{
				foreach (JProperty item in JObject.Parse(msg).Properties())
				{
					string text = item.Name;
					string text2 = ((item.Value.Type == JTokenType.String) ? ((string?)item.Value) : item.Value.ToString());
					JObject inner = null;
					try
					{
						if (text2 != null)
						{
							inner = JObject.Parse(text2);
						}
					}
					catch (Exception)
					{
						continue;
					}
					switch (text)
					{
					case "201":
						HandleEMemcCommandJObject(inner);
						break;
					case "200":
						HandleVSRCommandJObject(inner);
						break;
					case "23":
						HandlePlayerFpsAck(inner);
						break;
					case "5":
						HandleModelQualityAck(inner);
						break;
					default:
						HandleOtherCommand(text, inner);
						break;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		private void HandleEMemcCommandJObject(JObject inner)
		{
			if (inner != null)
			{
				if (inner.TryGetValue("isSupport", out JToken value))
				{
					HandleEMemcSupport((string?)value);
				}
				if (inner.TryGetValue("switchLevel", out value))
				{
					HandleEMemcSwitchLevel((string?)value);
				}
				else if (inner.TryGetValue("switchState", out value))
				{
					HandleEMemcSwitch((string?)value);
				}
				if (inner.TryGetValue("insertFrameGear", out value))
				{
					HandleEMemcGear((string?)value);
				}
			}
		}

		private void HandleVSRCommandJObject(JObject inner)
		{
			if (inner != null)
			{
				if (inner.TryGetValue("sdkEnable", out JToken value))
				{
					HandleSdkEnable((string?)value);
				}
				if (inner.TryGetValue("isSupport", out value))
				{
					HandleVsrSupport((string?)value);
				}
				if (inner.TryGetValue("switchLevel", out value))
				{
					HandleVsrSwitchLevel((string?)value);
				}
				else if (inner.TryGetValue("switchState", out value))
				{
					HandleVsrSwitch((string?)value);
				}
				if (inner.TryGetValue("superResolutionGear", out value))
				{
					HandleVsrGear((string?)value);
				}
			}
		}

		private static void HandleOtherCommand(string key, JObject inner)
		{
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: Unhandled key `{key}` with payload `{inner}`");
		}

		private void HandleEMemcSupport(string supportValue)
		{
			bool flag = supportValue.Equals("true", StringComparison.OrdinalIgnoreCase);
			bool flag2 = VivoGameBridge.ShouldDisable();
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: EMemc Support: {flag}, ShouldDisable: {flag2}");
		}

		private void HandleEMemcSwitch(string switchValue)
		{
			bool flag = bool.TryParse(switchValue, out var result);
			if (!flag && int.TryParse(switchValue, out var result2))
			{
				result = result2 != 0;
				flag = true;
			}
			if (flag)
			{
				bool flag2 = VivoGameBridge.ShouldDisable();
				bool flag3 = !flag2 & result;
				UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: EMemc switchState={result}, ShouldDisable={flag2}");
				if (memcEnable != flag3)
				{
					memcEnable = flag3;
				}
			}
		}

		private void HandleEMemcSwitchLevel(string switchLevelValue)
		{
			if (int.TryParse(switchLevelValue, out var result))
			{
				result = Mathf.Clamp(result, 0, 4);
				bool flag = VivoGameBridge.ShouldDisable();
				bool flag2 = !flag && result != 0;
				UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: EMemc Switch Level changed to: {result}, ShouldDisable: {flag}");
				if (memcEnable != flag2)
				{
					memcEnable = flag2;
				}
			}
		}

		private void HandlePlayerFpsAck(JObject inner)
		{
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: PlayerFPS ack received: {inner}");
		}

		private void HandleModelQualityAck(JObject inner)
		{
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: ModelQuality ack received: {inner}");
		}

		private void HandleEMemcGear(string gearValue)
		{
		}

		private void HandleVsrSupport(string supportValue)
		{
			bool flag = supportValue.Equals("true", StringComparison.OrdinalIgnoreCase);
			bool flag2 = VivoGameBridge.ShouldDisable();
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: VSR Support: {flag}, ShouldDisable: {flag2}");
		}

		private void HandleVsrSwitch(string switchValue)
		{
			bool flag = bool.TryParse(switchValue, out var result);
			if (!flag && int.TryParse(switchValue, out var result2))
			{
				result = result2 != 0;
				flag = true;
			}
			if (flag)
			{
				bool flag2 = VivoGameBridge.ShouldDisable();
				bool flag3 = !flag2 & result;
				UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: VSR switchState={result}, ShouldDisable={flag2}");
				if (vsrEnable != flag3)
				{
					vsrEnable = flag3;
				}
			}
		}

		private void HandleVsrSwitchLevel(string switchLevelValue)
		{
			if (int.TryParse(switchLevelValue, out var result))
			{
				result = Mathf.Clamp(result, 0, 2);
				bool flag = VivoGameBridge.ShouldDisable();
				bool flag2 = !flag && result != 0;
				UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: VSR Switch Level changed to: {result}, ShouldDisable: {flag}");
				if (vsrEnable != flag2)
				{
					vsrEnable = flag2;
				}
			}
		}

		private void HandleVsrGear(string gearValue)
		{
		}

		private void HandleSdkEnable(string enableValue)
		{
			bool flag = bool.TryParse(enableValue, out var result);
			if (!flag && int.TryParse(enableValue, out var result2))
			{
				result = result2 != 0;
				flag = true;
			}
			if (!flag)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: UDS: invalid sdkEnable value: " + enableValue);
				return;
			}
			UnityEngine.Debug.Log($"VivoGameDemoLog: UDS: sdkEnable resolved: {result}");
			NotifySdkStateChanged(result);
			OnSdkEnableResolved?.Invoke(result);
		}
	}
}
