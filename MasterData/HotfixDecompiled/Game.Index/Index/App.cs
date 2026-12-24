namespace Index
{
	public class App
	{
		public static App Instance;

		static App()
		{
			Instance = new App();
		}

		private App()
		{
		}

		public void Destroy()
		{
			if (WrappersManagerImpl.IsPatched(0))
			{
				WrappersManagerImpl.GetPatch(0).__Gen_Wrap_0(this);
			}
		}

		public void Init()
		{
			if (WrappersManagerImpl.IsPatched(1))
			{
				WrappersManagerImpl.GetPatch(1).__Gen_Wrap_0(this);
				return;
			}
			Application.targetFrameRate = 60;
			Time.fixedDeltaTime = 1f / 60f;
			ScreenKeepAwake.OnEnterForeground();
			Application.logMessageReceived += LogHandler;
		}

		public void LogHandler(string logString, string stackTrace, LogType type)
		{
			if (WrappersManagerImpl.IsPatched(4))
			{
				WrappersManagerImpl.GetPatch(4).__Gen_Wrap_2(this, logString, stackTrace, type);
				return;
			}
			LogManager.ForwardUnityLog(logString);
			if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
			{
				LogManager.ForwardUnityLog(stackTrace);
			}
		}

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(5))
			{
				WrappersManagerImpl.GetPatch(5).__Gen_Wrap_0(this);
			}
		}
	}
}
