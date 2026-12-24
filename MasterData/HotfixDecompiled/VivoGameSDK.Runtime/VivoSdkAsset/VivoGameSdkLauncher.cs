namespace VivoSdkAsset
{
	public class VivoGameSdkLauncher : MonoBehaviour
	{
		private const int DefaultTargetHeight = 720;

		private const string SeparateUIFeatureAssemblyQualifiedName = "VGame.Rendering.SeparateUIFeature, Game.RenderCore.Runtime";

		private static int s_pendingPlayerFPS;

		private static int s_pendingSuperResolutionSwitchLevel = -1;

		private static VivoGameSdkApp s_initializedApp;

		private static bool s_runtimeAllowed;

		private static Func<bool, bool> s_projectGraphicsOverrideCallback;

		private static VivoGameSdkLauncher _instance;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_instance = null;
			s_pendingPlayerFPS = 0;
			s_pendingSuperResolutionSwitchLevel = -1;
			s_initializedApp = null;
			s_runtimeAllowed = false;
			s_projectGraphicsOverrideCallback = null;
		}

		[Preserve]
		public static void RegisterProjectGraphicsOverrideCallback(Func<bool, bool> callback)
		{
			s_projectGraphicsOverrideCallback = callback;
		}

		internal static bool ApplyProjectGraphicsOverride(bool enabled)
		{
			if (s_projectGraphicsOverrideCallback == null)
			{
				UnityEngine.Debug.LogError("VivoGameDemoLog: Project graphics override callback is not registered.");
				return false;
			}
			try
			{
				return s_projectGraphicsOverrideCallback(enabled);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: Project graphics override failed: {ex.GetBaseException()}");
				return false;
			}
		}

		[Preserve]
		public static void InitializeSdk()
		{
			s_runtimeAllowed = true;
			if (s_initializedApp != null)
			{
				s_initializedApp.SetRuntimeAllowed(allowed: true);
			}
			else if (!(_instance != null))
			{
				GameObject gameObject = new GameObject("VivoSDKLauncher");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				_instance = gameObject.AddComponent<VivoGameSdkLauncher>();
			}
		}

		[Preserve]
		public static void DisableRuntime()
		{
			s_runtimeAllowed = false;
			s_initializedApp?.SetRuntimeAllowed(allowed: false);
		}

		[Preserve]
		public static void ManualInit()
		{
			InitializeSdk();
		}

		[Preserve]
		public static void SetPlayerFPS(int fps)
		{
			if (fps <= 0)
			{
				s_pendingPlayerFPS = 0;
				UnityEngine.Debug.Log($"VivoGameDemoLog: [PlayerFPS] Ignore unsupported value: {fps}");
			}
			else if (fps != 30 && fps != 40 && fps != 45 && fps != 60 && fps != 90 && fps != 120)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: [PlayerFPS] Unsupported value: {fps}");
			}
			else
			{
				UnityEngine.Debug.Log($"VivoGameDemoLog: [PlayerFPS] SetPlayerFPS requested, fps={fps}, sdkInitialized={s_initializedApp != null}");
				s_pendingPlayerFPS = fps;
				TryApplyPendingPlayerFPS();
			}
		}

		private static void TryApplyPendingPlayerFPS()
		{
			if (s_pendingPlayerFPS > 0 && !(s_initializedApp == null))
			{
				int num = s_pendingPlayerFPS;
				s_initializedApp.PlayerFPS = num;
				int num2 = VivoGameBridge.UDS_SetPlayerFPS(num, 0);
				if (num2 == 0)
				{
					s_pendingPlayerFPS = 0;
				}
				UnityEngine.Debug.Log($"VivoGameDemoLog: [PlayerFPS] UDS_SetPlayerFPS({num}) ret={num2}");
			}
		}

		[Preserve]
		public static void SetSuperResolutionSwitchLevel(int level)
		{
			if (level < 0 || level > 2)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: [VSR] Unsupported switch level: {level}");
				return;
			}
			s_pendingSuperResolutionSwitchLevel = level;
			TryApplyPendingSuperResolutionSwitchLevel();
		}

		private static void TryApplyPendingSuperResolutionSwitchLevel()
		{
			if (s_pendingSuperResolutionSwitchLevel >= 0 && !(s_initializedApp == null))
			{
				int num = s_pendingSuperResolutionSwitchLevel;
				int num2 = VivoGameBridge.UDS_SetSuperResolutionSwitchLevel(num, 0);
				if (num2 == 0)
				{
					s_pendingSuperResolutionSwitchLevel = -1;
				}
				UnityEngine.Debug.Log($"VivoGameDemoLog: [VSR] UDS_SetSuperResolutionSwitchLevel({num}) ret={num2}");
			}
		}

		private IEnumerator Start()
		{
			while (s_runtimeAllowed && (!Application.isFocused || Camera.main == null))
			{
				yield return null;
			}
			if (!s_runtimeAllowed)
			{
				AbortInitialization("runtime switch disabled before initialization", logError: false);
				yield break;
			}
			yield return new WaitForEndOfFrame();
			if (!s_runtimeAllowed)
			{
				AbortInitialization("runtime switch disabled while waiting for render ready", logError: false);
				yield break;
			}
			Camera main = Camera.main;
			if (main == null)
			{
				AbortInitialization("MainCamera lost before SDK initialization");
				yield break;
			}
			UnityEngine.Debug.Log($"VivoGameDemoLog: [Launcher] render ready at frame={Time.frameCount}, camera={main.name}, resolution={Screen.width}x{Screen.height}");
			try
			{
				VivoGameBridge.Init();
				VivoGameSdkApp newApp = VivoGameSdkEntry.newApp;
				if (newApp == null)
				{
					throw new InvalidOperationException("VivoGameSdkApp init failed");
				}
				int width = Screen.width;
				int height = Screen.height;
				newApp.SetRenderTextureRes(width, height, width, height);
				if (!newApp.SetMainCamera(main))
				{
					throw new InvalidOperationException("failed to bind MainCamera");
				}
				newApp.SetRuntimeAllowed(s_runtimeAllowed);
				newApp.InitSDKAppSetting();
				if (!newApp.NotifySdkInitialized())
				{
					throw new InvalidOperationException("SDK initialization is incomplete");
				}
				s_initializedApp = newApp;
				TryApplyPendingPlayerFPS();
				TryApplyPendingSuperResolutionSwitchLevel();
			}
			catch (Exception ex)
			{
				AbortInitialization($"SDK initialization failed: {ex.GetBaseException()}");
				yield break;
			}
			_instance = null;
			UnityEngine.Object.Destroy(gameObject);
		}

		private void AbortInitialization(string reason, bool logError = true)
		{
			if (logError)
			{
				UnityEngine.Debug.LogError("VivoGameDemoLog: [VivoGameSdkLauncher] " + reason + ".");
			}
			else
			{
				UnityEngine.Debug.Log("VivoGameDemoLog: [VivoGameSdkLauncher] " + reason + ".");
			}
			if (_instance == this)
			{
				_instance = null;
			}
			UnityEngine.Object.Destroy(gameObject);
		}

		internal static bool GetSeparateUIRuntimeEnabled()
		{
			try
			{
				PropertyInfo propertyInfo = Type.GetType("VGame.Rendering.SeparateUIFeature, Game.RenderCore.Runtime")?.GetProperty("RuntimeEnabled", BindingFlags.Static | BindingFlags.Public);
				return propertyInfo != null && (bool)propertyInfo.GetValue(null);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: [Launcher] Failed to get SeparateUIFeature runtime state: {arg}");
				return false;
			}
		}

		internal static bool SetSeparateUIRuntimeEnabled(bool enabled)
		{
			try
			{
				MethodInfo methodInfo = Type.GetType("VGame.Rendering.SeparateUIFeature, Game.RenderCore.Runtime")?.GetMethod("SetRuntimeEnabled", BindingFlags.Static | BindingFlags.Public);
				if (methodInfo == null)
				{
					return false;
				}
				methodInfo.Invoke(null, new object[1] { enabled });
				UnityEngine.Debug.Log($"VivoGameDemoLog: [Launcher] SeparateUIFeature runtime enabled={enabled}");
				return true;
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"VivoGameDemoLog: [Launcher] Failed to set SeparateUIFeature runtime state: {arg}");
				return false;
			}
		}

		internal static void ApplySrInputGearResolution()
		{
			int outWidth = 0;
			int outHeight = 0;
			int num = VivoGameBridge.UDS_GetSuperResolutionInputGear(ref outWidth, ref outHeight, 0);
			UnityEngine.Debug.Log("VivoGameDemoLog: [Launcher] UDS_GetSuperResolutionInputGear " + $"ret={num}, out_width={outWidth}, out_height={outHeight}");
			int num3;
			int num2;
			if (num == 0 && outWidth > 0 && outHeight > 0)
			{
				num2 = outWidth;
				num3 = outHeight;
				if ((num2 & 1) == 1)
				{
					num2++;
				}
				if ((num3 & 1) == 1)
				{
					num3++;
				}
				UnityEngine.Debug.Log("VivoGameDemoLog: [Launcher] SetResolution -> " + $"{num2}x{num3} (from UDS, ret={num})");
				Screen.SetResolution(num2, num3, FullScreenMode.FullScreenWindow);
				return;
			}
			num2 = 0;
			num3 = 720;
			UnityEngine.Debug.LogWarning($"VivoGameDemoLog: [Launcher] UDS ret={num}, " + $"outWidth={outWidth}, outHeight={outHeight}, " + $"fallback to default {num3}p.");
			Resolution currentResolution = Screen.currentResolution;
			float num4 = ((currentResolution.height > 0) ? ((float)currentResolution.width / (float)currentResolution.height) : 2.2222223f);
			num2 = Mathf.RoundToInt((float)num3 * num4);
			if ((num2 & 1) == 1)
			{
				num2++;
			}
			UnityEngine.Debug.Log("VivoGameDemoLog: [Launcher] SetResolution -> " + $"{num2}x{num3} (fallback, deviceAspect={num4:F3})");
			Screen.SetResolution(num2, num3, FullScreenMode.FullScreenWindow);
		}

		private void Update()
		{
		}
	}
}
