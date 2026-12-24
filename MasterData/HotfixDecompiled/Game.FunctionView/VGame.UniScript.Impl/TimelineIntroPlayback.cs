namespace VGame.UniScript.Impl
{
	public sealed class TimelineIntroPlayback : IBattlePresentationBlock
	{
		private const int LoadTimeoutSeconds = 10;

		private long loadDeadline;

		private readonly Clip_PlayVideo clip;

		public readonly string VideoUrl;

		public bool Started;

		public bool Finished;

		public System.Action Close;

		public Scene BattleScene { get; private set; }

		public TimelineIntroPlayback(Clip_PlayVideo clip)
		{
			this.clip = clip;
			VideoUrl = clip.VideoUrl;
		}

		public bool WaitForReplay(Scene scene)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (Stopwatch.GetTimestamp() >= loadDeadline)
					{
						num = 3;
						break;
					}
					goto IL_00dc;
				case 1:
				{
					((TimelineIntroPlayback)(this)).BattleScene = (Scene)(scene);
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Evt_PlayTimelineIntro evt_PlayTimelineIntro = new Evt_PlayTimelineIntro
					{
						Playback = this
					};
					TraceRt.ViewEnter((367134296));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PlayTimelineIntro));
					TraceRt.ViewExit();
					goto IL_00f4;
				}
				case 2:
					if (loadDeadline != 0L)
					{
						num = 5;
						break;
					}
					goto IL_00dc;
				case 0:
					if (!Finished)
					{
						num = 2;
						break;
					}
					goto IL_00dc;
				case 8:
					return (Finished ? 1 : 0) == 0;
				case 3:
					Log.Error((string)(ZString.Concat((string)("技能前置视频加载超时 "), (string)(VideoUrl))));
					Finished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00dc;
				default:
					if (!Started)
					{
						num = 1;
						break;
					}
					goto IL_00f4;
				case 6:
					num = ((!Started) ? 7 : 8);
					break;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_00dc:
					num = 6;
					break;
					IL_00f4:
					num = 0;
					break;
				}
			}
		}

		public void BeginLoading()
		{
			loadDeadline = Stopwatch.GetTimestamp() + (10) * Stopwatch.Frequency;
		}

		public void OnReady()
		{
			loadDeadline = ExprUtility.Multiply((-1691519837), (0));
		}

		public void BeforeReplay()
		{
			clip.IsReplayingIntro = (byte)(1) != 0;
		}

		public void Release()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				clip.IsReplayingIntro = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Finished = (byte)(1) != 0;
				System.Action close = Close;
				if (close == null)
				{
					action = close;
					num = 0;
				}
				else
				{
					action = close;
					num = 1;
				}
			}
		}
	}
}
