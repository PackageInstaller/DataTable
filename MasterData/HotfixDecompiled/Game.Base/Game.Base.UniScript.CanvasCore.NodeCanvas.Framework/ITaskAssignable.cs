namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public interface ITaskAssignable : IGraphElement
	{
		Task task { get; set; }
	}
}
