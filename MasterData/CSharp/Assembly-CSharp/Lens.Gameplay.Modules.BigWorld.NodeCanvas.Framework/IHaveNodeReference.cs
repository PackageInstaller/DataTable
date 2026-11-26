namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

public interface IHaveNodeReference : IGraphElement
{
	INodeReference targetReference { get; }
}
