namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class AFSMActionTaskHandler<T> : AActionTaskHandler where T : ActionTask
	{
		public override void OnExecute(ActionTask task)
		{
			OnExecute(task as T);
		}

		protected virtual void OnExecute(T task)
		{
		}

		public override void OnUpdate(ActionTask task)
		{
			OnUpdate(task as T);
		}

		protected virtual void OnUpdate(T task)
		{
		}

		public override void OnStop(ActionTask task, bool interrupted)
		{
			OnStop(task as T, interrupted);
		}

		protected virtual void OnStop(T task, bool interrupted)
		{
		}
	}
}
