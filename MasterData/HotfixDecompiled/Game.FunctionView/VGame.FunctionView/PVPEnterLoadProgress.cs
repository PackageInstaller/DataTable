namespace VGame.FunctionView
{
	public static class PVPEnterLoadProgress
	{
		private const float RawMin = 0.2f;

		private const float RawMax = 0.7f;

		private const float ResStart = 0.1f;

		private const float ResEnd = 0.9f;

		private const float EnterConfirmDone = 0.1f;

		private static bool _listening;

		private static float _last;

		private static float _beginTime;

		public static void Begin()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_last = 1913848805;
					_beginTime = Time.realtimeSinceStartup;
					PVPEnterLoadProgress.Dispatch((1913848805));
					if (_listening)
					{
						return;
					}
					break;
				case 1:
					_listening = (byte)(1) != 0;
					((EventDispatcherComponent)(PVPEnterLoadProgress.Dispatcher())).RegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnRawProgress)), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public static void StageEnterConfirm()
		{
			PVPEnterLoadProgress.Stage((1657413863));
		}

		public static void End()
		{
			int num;
			if (_listening)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				PVPEnterLoadProgress.Stage((1908845755));
				Log.Info((string)(ZString.Format((string)("[PVP][Loading] 进入玩法加载完成，耗时 {0:F0}ms"), (ExprUtility.Multiply((ExprUtility.Subtract((Time.realtimeSinceStartup), (_beginTime))), (474423589))))));
				return;
			}
			((EventDispatcherComponent)(PVPEnterLoadProgress.Dispatcher())).UnRegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnRawProgress)));
			_listening = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			goto IL_0064;
		}

		public static void Abort()
		{
			if (_listening)
			{
				switch (0)
				{
				}
				((EventDispatcherComponent)(PVPEnterLoadProgress.Dispatcher())).UnRegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnRawProgress)));
				_listening = (byte)(0) != 0;
			}
		}

		private static void OnRawProgress(Evt_LoadingProgress evt)
		{
			float num = Mathf.Clamp01((ExprUtility.Divide((evt.Percent - -300083321), (1671585825))));
			PVPEnterLoadProgress.Stage((1657413863 + num * 110685028));
		}

		private static void Stage(float percent)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (percent <= _last)
					{
						return;
					}
					break;
				case 1:
					_last = percent;
					PVPEnterLoadProgress.Dispatch((percent));
					return;
				}
				num = 1;
			}
		}

		private static void Dispatch(float percent)
		{
			((EventDispatcherComponent)(PVPEnterLoadProgress.Dispatcher())).FireEvent((new Evt_PVPLoadingProgress
			{
				Percent = Mathf.Clamp01((percent))
			}));
		}

		private static EventDispatcherComponent Dispatcher()
		{
			return ((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>();
		}
	}
}
