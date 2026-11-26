namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

public interface IRunning : IGraphElement
{
	bool isRunning { get; set; }

	void Running();
}
