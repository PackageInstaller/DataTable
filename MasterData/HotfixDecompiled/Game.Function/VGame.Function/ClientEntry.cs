namespace VGame.Function
{
	[ClientEntry]
	public class ClientEntry
	{
		public static GameApp app;

		private const int FirstClientSceneId = 1;

		[UsedImplicitly]
		public static void DllPostLoad(bool pDataDev)
		{
			HotUpdateFileMirror.MirrorEngConfig();
			ReflectionTools.CollectAllTypes();
			TraceRt.ViewEnter((73273881));
			BattleHostInstall.Install();
			TraceRt.ViewExit();
			app = new GameApp();
		}

		[UsedImplicitly]
		public static void FixedUpdate()
		{
		}

		[UsedImplicitly]
		public static void Update()
		{
		}

		[UsedImplicitly]
		public static void LateUpdate()
		{
		}

		public static void OnApplicationFocus(bool hasFocus)
		{
		}

		public static void OnApplicationPause(bool pauseStatus)
		{
			try
			{
				int num = 2;
				ClientSceneManagerComponent clientSceneManagerComponent = default;
				Scene scene2 = default;
				object obj2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 4:
						obj = ((ClientSceneManagerComponent)(clientSceneManagerComponent)).Get((1));
						goto IL_0078;
					case 3:
						obj = null;
						goto IL_0078;
					case 1:
						scene2 = (Scene)obj2;
						if (scene2 != null)
						{
							num = 0;
							break;
						}
						return;
					default:
					{
						ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
						if (instance == null)
						{
							clientSceneManagerComponent = instance;
							num = 3;
						}
						else
						{
							clientSceneManagerComponent = instance;
							num = 4;
						}
						break;
					}
					case 0:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = scene2;
							Evt_ApplicationPause evt_ApplicationPause = new Evt_ApplicationPause
							{
								Paused = pauseStatus
							};
							TraceRt.ViewEnter((235680711));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ApplicationPause));
							TraceRt.ViewExit();
							return;
						}
						IL_0078:
						obj2 = obj;
						num = 1;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
			}
		}

		public static void OnApplicationQuit()
		{
		}
	}
}
