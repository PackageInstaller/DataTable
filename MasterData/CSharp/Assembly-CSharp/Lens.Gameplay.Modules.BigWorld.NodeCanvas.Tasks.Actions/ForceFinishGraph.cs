using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Utility")]
[Description("Force Finish the current graph this Task is assigned to.")]
public class ForceFinishGraph : ActionTask
{
	public CompactStatus finishStatus = CompactStatus.Success;

	protected override void OnExecute()
	{
		Graph graph = ownerSystem as Graph;
		if (graph != null)
		{
			graph.Stop(finishStatus == CompactStatus.Success);
		}
		EndAction(finishStatus == CompactStatus.Success);
	}
}
