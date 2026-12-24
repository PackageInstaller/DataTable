namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public interface IHaveNodeReference : IGraphElement
	{
		INodeReference targetReference { get; }
	}
}
