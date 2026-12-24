namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class AConditionTaskHandler<T> : AConditionTaskHandler where T : class
	{
		public override bool OnCheck(ConditionTask task)
		{
			return OnCheck(task as T);
		}

		protected abstract bool OnCheck(T task);

		public override void OnCheckTrue(ConditionTask task)
		{
			OnCheckTrue(task as T);
		}

		protected virtual void OnCheckTrue(T task)
		{
		}

		public virtual string GetDescription(T task)
		{
			return string.Empty;
		}

		public override string GetDescription(ConditionTask task)
		{
			return GetDescription(task as T);
		}
	}
}
