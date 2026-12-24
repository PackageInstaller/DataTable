namespace Game.Base.UniScript.TL
{
	public abstract class AActionClipHandler : AHandler
	{
		private sealed class ClipUpdateCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				((AActionClipHandler)((AActionClipHandler)target)).ReplayClipUpdate((ActionClip)((ActionClip)argument), (FP.FromRaw((extra))));
			}
		}

		private sealed class ClipTimeUpdateCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				((AActionClipHandler)((AActionClipHandler)target)).ReplayClipTimeUpdate((ActionClip)((ActionClip)argument), (FP.FromRaw((extra))));
			}
		}

		private sealed class ClipViewUpdateCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				((AActionClipHandler)((AActionClipHandler)target)).ReplayClipViewUpdate((ActionClip)((ActionClip)argument), (FP.FromRaw((extra))));
			}
		}

		private sealed class ClipCallInvoker : IPresentationCommandInvoker
		{
			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				int num = 4;
				long num4 = default;
				AActionClipHandler aActionClipHandler = default;
				ActionClip actionClip = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						switch ((int)num4)
						{
						case 6:
							num = 9;
							break;
						default:
							return;
						case 4:
							num = 1;
							break;
						case 2:
							num = 2;
							break;
						case 5:
							num = 3;
							break;
						case 1:
							num = 5;
							break;
						case 0:
							num = 8;
							break;
						case 3:
							num = 7;
							break;
						}
						break;
					case 7:
						((AActionClipHandler)(aActionClipHandler)).ReplayExit((ActionClip)(actionClip));
						return;
					case 3:
						((AActionClipHandler)(aActionClipHandler)).ReplayRootDisabled((ActionClip)(actionClip));
						return;
					case 2:
						((AActionClipHandler)(aActionClipHandler)).ReplayReverseEnter((ActionClip)(actionClip));
						return;
					case 1:
						((AActionClipHandler)(aActionClipHandler)).ReplayResume((ActionClip)(actionClip), ((((ulong)(extra & (-1777630766 ^ -9010057660333325870L)) > (ulong)(0)) ? ((byte)1) : ((byte)0))) != 0);
						return;
					case 8:
						((AActionClipHandler)(aActionClipHandler)).ReplayInitialize((ActionClip)(actionClip));
						return;
					case 6:
						return;
					case 5:
						((AActionClipHandler)(aActionClipHandler)).ReplayEnter((ActionClip)(actionClip));
						return;
					default:
					{
						aActionClipHandler = (AActionClipHandler)target;
						actionClip = (ActionClip)argument;
						long num2 = extra & (255);
						long num3 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						if ((ulong)num3 > (ulong)6)
						{
							num4 = num3;
							num = 6;
						}
						else
						{
							num4 = num3;
							num = 0;
						}
						break;
					}
					case 9:
						((AActionClipHandler)(aActionClipHandler)).ReplayRootDestroyed((ActionClip)(actionClip));
						return;
					}
				}
			}
		}

		internal static readonly IPresentationCommandInvoker UpdateCommandInvoker = new ClipUpdateCommandInvoker();

		internal static readonly IPresentationCommandInvoker TimeUpdateCommandInvoker = new ClipTimeUpdateCommandInvoker();

		internal static readonly IPresentationCommandInvoker ViewUpdateCommandInvoker = new ClipViewUpdateCommandInvoker();

		internal static readonly IPresentationCommandInvoker CallInvoker = new ClipCallInvoker();

		protected const long CallInitialize = 1L;

		protected const long CallEnter = 2L;

		protected const long CallReverseEnter = 3L;

		protected const long CallExit = 4L;

		protected const long CallResume = 5L;

		protected const long CallRootDisabled = 6L;

		protected const long CallRootDestroyed = 7L;

		protected const long InEditorBit = 4294967296L;

		public virtual bool AllowOnWorker => (byte)(1) != 0;

		public virtual bool CanViewSeek => (byte)(0) != 0;

		public static bool IsEnterCommand(in PresentationCommand command)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.And((command.Extra), (255)) == 2;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((command.Invoker != CallInvoker) ? 1 : 2);
			}
		}

		public static bool IsExitCommand(in PresentationCommand command)
		{
			int num = 2;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return num2 == 7;
				case 0:
					num = ((num2 == 4) ? 4 : 1);
					break;
				default:
					num2 = command.Extra & ExprUtility.Xor((-1274468328), (-1274468121));
					num = ((command.Invoker == CallInvoker) ? 0 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public virtual bool OnInitialize(ActionClip clip)
		{
			return (byte)(1) != 0;
		}

		public virtual void Enter(ActionClip clip)
		{
		}

		public virtual void ReverseEnter(ActionClip clip)
		{
		}

		public virtual void Exit(ActionClip clip)
		{
		}

		public virtual void OnUpdate(ActionClip clip, FP time)
		{
		}

		public virtual void OnTimeUpdate(ActionClip clip, FP time)
		{
		}

		public virtual void OnViewUpdate(ActionClip clip, FP time)
		{
		}

		internal virtual void ReplayClipUpdate(ActionClip clip, FP time)
		{
		}

		internal virtual void ReplayClipTimeUpdate(ActionClip clip, FP time)
		{
		}

		internal virtual void ReplayClipViewUpdate(ActionClip clip, FP time)
		{
		}

		internal virtual void ReplayInitialize(ActionClip clip)
		{
		}

		internal virtual void ReplayEnter(ActionClip clip)
		{
		}

		internal virtual void ReplayReverseEnter(ActionClip clip)
		{
		}

		internal virtual void ReplayExit(ActionClip clip)
		{
		}

		internal virtual void ReplayResume(ActionClip clip, bool inEditor)
		{
		}

		internal virtual void ReplayRootDisabled(ActionClip clip)
		{
		}

		internal virtual void ReplayRootDestroyed(ActionClip clip)
		{
		}

		public virtual void OnResume(ActionClip clip, bool inEditor = false)
		{
		}

		public virtual void OnRootDisabled(ActionClip clip)
		{
		}

		public virtual void RootDestroyed(ActionClip clip)
		{
		}

		public virtual void OnViewSeek(ActionClip clip, FP elapsed)
		{
		}
	}
}
