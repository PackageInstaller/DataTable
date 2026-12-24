namespace VivoSdkAsset
{
	public abstract class VivoGameSdkEntry
	{
		private static VivoGameSdkApp _app;

		private static VivoGameMonitor _monitor;

		public static VivoGameSdkApp newApp => _app ?? (_app = CreateSdkApp());

		public static VivoGameMonitor newMonitor => _monitor ?? (_monitor = CreateMonitor());

		private static VivoGameSdkApp CreateSdkApp()
		{
			VivoGameMonitor vivoGameMonitor = newMonitor;
			if (vivoGameMonitor == null)
			{
				UnityEngine.Debug.LogError("VivoGameDemoLog: [VivoGameSdkEntry] Monitor is null – aborting SDK init.");
				return null;
			}
			if (!vivoGameMonitor.gameObject.TryGetComponent<VivoGameSdkApp>(out var component))
			{
				component = vivoGameMonitor.gameObject.AddComponent<VivoGameSdkApp>();
			}
			vivoGameMonitor.RegisterDataProvider(new FrameProcessorDataProvider());
			UnityEngine.Object.DontDestroyOnLoad(vivoGameMonitor.gameObject);
			component.OnPluginEnableChanged += vivoGameMonitor.ApplyEofState;
			vivoGameMonitor.ApplyEofState(component.pluginEnable);
			return component;
		}

		private static VivoGameMonitor CreateMonitor()
		{
			VivoGameMonitor vivoGameMonitor = VivoGameMonitor.VgGameMonitor;
			if (vivoGameMonitor == null)
			{
				vivoGameMonitor = VivoGameMonitor.CreateGlobalGameMonitor();
			}
			if (vivoGameMonitor == null)
			{
				UnityEngine.Debug.LogError("VivoGameDemoLog: [VivoGameSdkEntry] Failed to create global game monitor.");
			}
			return vivoGameMonitor;
		}
	}
}
