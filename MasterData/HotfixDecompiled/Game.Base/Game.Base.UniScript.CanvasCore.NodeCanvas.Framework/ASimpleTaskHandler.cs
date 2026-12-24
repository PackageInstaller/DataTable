namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class ASimpleTaskHandler<T> : ASimpleTaskHandler where T : SimpleTask
	{
		private static readonly bool IsViewScript = typeof(T).IsDefined(typeof(ViewScriptAttribute), (byte)(1) != 0);

		public override bool AllowOnWorker => (IsViewScript ? 1 : 0) == 0;

		protected static int PresentationOwnerViewId => ViewAgentReplay.CurrentViewId;

		public override void OnExecute(SimpleTask task)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((329700635));
			}
			if (!((ASimpleTaskHandler)(this)).AllowOnWorker)
			{
				ASimpleTaskHandler.QueuePresentation((SimpleTask)(task), (ViewAgentReplay.Capture((((Task)(task)).agent))), (ASimpleTaskHandler)(this));
				return;
			}
			if (!IsViewScript)
			{
				OnExecute(task as T);
				return;
			}
			using (BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525))))))
			{
				OnExecute(task as T);
			}
		}

		protected virtual void OnExecute(T task)
		{
		}

		protected virtual PresentationTaskInputRequest GetPresentationInput(T task)
		{
			return default;
		}

		internal unsafe override PresentationTaskInput CaptureInput(SimpleTask task)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((509138888));
			}
			PresentationTaskInputRequest presentationInput = GetPresentationInput((T)task);
			return ((PresentationTaskInputRequest*)((nint)(&presentationInput)))->Capture((IUniAgent)(((Task)(task)).agent));
		}

		[LogTrackIgnore]
		internal override void ReplayExecute(SimpleTask task)
		{
			OnExecute((T)task);
		}

		public override void OnExecuteInEditor(SimpleTask task)
		{
			OnExecuteInEditor(task as T);
		}

		protected virtual void OnExecuteInEditor(T task)
		{
		}
	}
}
