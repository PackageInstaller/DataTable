using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("跟随者起飞", 0)]
[Category("Entity/LSA/Follow")]
public class TakeOff : ActionTask
{
	protected override void OnExecute()
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		FsmGlobalData globalData = aliveEntity.state.globalData;
		aliveEntity.state.SetTrigger(globalData.TakeOff);
		aliveEntity.state.SetBool(globalData.CanAir, v: true);
		if (aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			aliveEntity.state.SetInteger(globalData.CurrentMoveType, 1);
			aliveEntity.data.animator.SetInteger(AnimParamHash.CurrentMoveType, 1);
		}
		else if (aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)
		{
			aliveEntity.state.SetInteger(globalData.CurrentMoveType, 3);
			aliveEntity.data.animator.SetInteger(AnimParamHash.CurrentMoveType, 3);
		}
	}

	protected override void OnUpdate()
	{
		if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			EndAction(success: true);
		}
	}
}
