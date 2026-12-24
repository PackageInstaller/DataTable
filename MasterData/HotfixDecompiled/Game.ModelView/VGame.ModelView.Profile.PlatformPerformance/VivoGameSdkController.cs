namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class VivoGameSdkController
	{
		private const bool DefaultOnlineEnabled = false;

		private static bool s_onlineEnabled;

		private static bool s_autoInitializeTriggered;

		private static bool s_graphicsOverrideActive;

		public static void SetOnlineEnabled(bool enabled)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					VivoGameSdkController.InitializeSdk();
					return;
				case 0:
					VivoGameSdkController.DisableSdkRuntime();
					return;
				}
				s_onlineEnabled = enabled;
				if (!s_autoInitializeTriggered)
				{
					return;
				}
				num = ((!enabled) ? 0 : 1);
			}
		}

		public static void AutoInitialize()
		{
			if (s_autoInitializeTriggered)
			{
				return;
			}
			switch (0)
			{
			}
			s_autoInitializeTriggered = (byte)(1) != 0;
			if (s_onlineEnabled)
			{
				VivoGameSdkController.InitializeSdk();
			}
		}

		public static void ManualInit()
		{
			s_autoInitializeTriggered = (byte)(1) != 0;
			VivoGameSdkController.InitializeSdk();
		}

		private static void InitializeSdk()
		{
			VivoGameSdkLauncher.RegisterProjectGraphicsOverrideCallback((Func<bool, bool>)(new Func<bool, bool>(ApplyProjectGraphicsOverride)));
			VivoGameSdkLauncher.InitializeSdk();
		}

		private static void DisableSdkRuntime()
		{
			VivoGameSdkLauncher.DisableRuntime();
		}

		private static bool ApplyProjectGraphicsOverride(bool enabled)
		{
			return (enabled ? 0 : (s_graphicsOverrideActive ? 2 : 1)) switch
			{
				1 => (byte)(1) != 0, 
				2 => VivoGameSdkController.ExitVivoGraphicsMode(), 
				_ => VivoGameSdkController.EnterVivoGraphicsMode(), 
			};
		}

		private static bool EnterVivoGraphicsMode()
		{
			int num = 1;
			Camera camera = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					UnityEngine.Debug.LogError(("VivoGameDemoLog: Main Camera is null."));
					return (byte)(0) != 0;
				default:
					camera = UnityEngine.Rendering.Universal.RenderManager.GetCurrentCamera();
					num = ((!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				case 3:
					UnityEngine.Debug.LogError(("VivoGameDemoLog: UniversalRenderPipelineAsset is unavailable."));
					return (byte)(0) != 0;
				case 0:
					SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(((Camera)(camera)).GetUniversalAdditionalCameraData()));
					((Camera)(camera)).RefreshMSAA((MsaaQuality)(1));
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset == null) ? 3 : 2);
					break;
				case 2:
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).renderScale = (1908845755);
					s_graphicsOverrideActive = (byte)(1) != 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private static bool ExitVivoGraphicsMode()
		{
			PerformanceManager.ReApplyCustomSetting((PerformanceType)(6));
			PerformanceManager.ReApplyCustomSetting((PerformanceType)(8));
			PerformanceManager.ReApplyCustomSetting((PerformanceType)(7));
			s_graphicsOverrideActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}
	}
}
