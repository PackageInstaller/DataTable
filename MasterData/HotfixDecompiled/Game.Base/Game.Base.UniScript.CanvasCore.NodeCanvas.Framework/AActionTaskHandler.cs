namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class AActionTaskHandler<T> : AActionTaskHandler where T : ActionTask
	{
		private static readonly bool DefaultAllowOnWorker = (typeof(T).IsDefined(typeof(ViewScriptAttribute), (byte)(1) != 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		private static readonly Type[] TaskSignature;

		private readonly bool updateOverridden;

		public override bool AllowOnWorker => DefaultAllowOnWorker;

		protected AActionTaskHandler()
		{
			updateOverridden = IsUpdateOverridden(GetType());
		}

		private static bool IsUpdateOverridden(Type type)
		{
			MethodInfo method = type.GetMethod("OnUpdate", (BindingFlags)(52), null, TaskSignature, null);
			if (method != null)
			{
				return method.DeclaringType != typeof(AActionTaskHandler<T>);
			}
			return (byte)(0) != 0;
		}

		public unsafe override void OnExecute(ActionTask task)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((-1131054539), (557885487))));
			}
			if (((AActionTaskHandler)(this)).AllowOnWorker)
			{
				OnExecute(task as T);
			}
			else
			{
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AActionTaskHandler.CallInvoker), (this), (task), (1));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			}
			((ActionTask)(task)).EndAction();
		}

		protected virtual void OnExecute(T task)
		{
		}

		public override void OnExecuteInEditor(ActionTask task)
		{
			OnExecuteInEditor(task as T);
		}

		protected virtual void OnExecuteInEditor(T task)
		{
		}

		public unsafe override void OnUpdate(ActionTask task)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((37949159));
			}
			if (updateOverridden)
			{
				if (((AActionTaskHandler)(this)).AllowOnWorker)
				{
					OnUpdate(task as T);
					return;
				}
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AActionTaskHandler.UpdateCommandInvoker), (this), (task), (ExprUtility.Multiply((-1691519837), (0))));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(0))) != 0);
			}
		}

		protected virtual void OnUpdate(T task)
		{
		}

		internal override void ReplayTaskUpdate(ActionTask task)
		{
			OnUpdate(task as T);
		}

		public unsafe override void OnStop(ActionTask task, bool interrupted)
		{
			if (TraceRt.On)
			{
				TraceRt.E1((481171321), (interrupted ? 1 : 0));
			}
			if (((AActionTaskHandler)(this)).AllowOnWorker)
			{
				OnStop(task as T, interrupted);
				return;
			}
			long num = (interrupted ? 2 : 2);
			PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AActionTaskHandler.CallInvoker), (this), (task), (num));
			BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
		}

		[LogTrackIgnore]
		internal override void ReplayExecute(ActionTask task)
		{
			OnExecute(task as T);
		}

		[LogTrackIgnore]
		internal override void ReplayStop(ActionTask task, bool interrupted)
		{
			OnStop(task as T, interrupted);
		}

		protected virtual void OnStop(T task, bool interrupted)
		{
		}

		static AActionTaskHandler()
		{
			Type[] array = new Type[1];
			array[0] = typeof(T);
			TaskSignature = array;
		}
	}
}
