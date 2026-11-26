using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Time")]
[Description("Wait for one (the next) frame")]
public class WaitForOneFrame : LatentActionNode
{
	public override bool allowRoutineQueueing => false;

	public override IEnumerator Invoke()
	{
		yield return null;
	}
}
