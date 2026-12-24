namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class AActionTaskHandler : AHandler
	{
		private sealed class TaskUpdateCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				((AActionTaskHandler)((AActionTaskHandler)target)).ReplayTaskUpdate((ActionTask)((ActionTask)argument));
			}
		}

		private sealed class TaskCallInvoker : IPresentationCommandInvoker
		{
			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				int num = 2;
				AActionTaskHandler aActionTaskHandler = default;
				ActionTask actionTask = default;
				long num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((AActionTaskHandler)(aActionTaskHandler)).ReplayExecute((ActionTask)(actionTask));
						return;
					default:
						aActionTaskHandler = (AActionTaskHandler)target;
						actionTask = (ActionTask)argument;
						num2 = extra & ExprUtility.Xor((-1274468328), (-1274468121));
						num = ((num2 != (1)) ? 1 : 0);
						break;
					case 1:
						if (num2 == 2)
						{
							num = 3;
							break;
						}
						return;
					case 3:
						((AActionTaskHandler)(aActionTaskHandler)).ReplayStop((ActionTask)(actionTask), ((((ulong)(extra & (-1777630766 ^ -9010057660333325870L)) > (ulong)(0)) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
				}
			}
		}

		internal static readonly IPresentationCommandInvoker UpdateCommandInvoker = new TaskUpdateCommandInvoker();

		internal static readonly IPresentationCommandInvoker CallInvoker = new TaskCallInvoker();

		protected const long CallExecute = 1L;

		protected const long CallStop = 2L;

		protected const long InterruptedBit = 4294967296L;

		public virtual bool AllowOnWorker => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public static bool IsExecuteCommand(in PresentationCommand command)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.And((command.Extra), (ExprUtility.Xor((-1274468328), (-1274468121)))) == (1);
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((command.Invoker == CallInvoker) ? 0 : 1);
			}
		}

		public abstract void OnExecute(ActionTask task);

		public virtual void OnExecuteInEditor(ActionTask task)
		{
		}

		public virtual void OnUpdate(ActionTask task)
		{
		}

		internal virtual void ReplayTaskUpdate(ActionTask task)
		{
		}

		internal virtual void ReplayExecute(ActionTask task)
		{
		}

		internal virtual void ReplayStop(ActionTask task, bool interrupted)
		{
		}

		public abstract void OnStop(ActionTask task, bool interrupted);
	}
}
