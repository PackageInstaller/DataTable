namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class AConditionTaskHandler : AHandler
	{
		public abstract bool OnCheck(ConditionTask task);

		public abstract void OnCheckTrue(ConditionTask task);

		public abstract string GetDescription(ConditionTask task);
	}
}
