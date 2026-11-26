using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("操作Entity逻辑状态机", 0)]
[Description("操作Entity的逻辑状态机")]
public class SetLogicFSMAction : EntityOneBaseAction
{
	[Name("暂停fsm", 0)]
	public new BBParameter<bool> isPaused;

	protected override bool OnPlay()
	{
		if (entity != null)
		{
			entity.GetEntity<AliveEntity>().state.SetPause(isPaused.value, EFsmPauseSourceType.BehaviorTree);
		}
		return true;
	}
}
