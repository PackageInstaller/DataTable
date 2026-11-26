using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Time")]
[Description("Wait until the end of current frame")]
public class WaitForEndOfFrame : LatentActionNode
{
	public override bool allowRoutineQueueing => false;

	public override IEnumerator Invoke()
	{
		yield return new UnityEngine.WaitForEndOfFrame();
	}
}
