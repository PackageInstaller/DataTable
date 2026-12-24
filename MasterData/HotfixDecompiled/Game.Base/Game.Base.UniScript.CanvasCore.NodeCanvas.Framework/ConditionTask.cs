namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class ConditionTask<T> : ConditionTask where T : class
	{
		public sealed override Type agentType => typeof(T);

		public new T agent => ((Task)(this)).agent as T;
	}
}
