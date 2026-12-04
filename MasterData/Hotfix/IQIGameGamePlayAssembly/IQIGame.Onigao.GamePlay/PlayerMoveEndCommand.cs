using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerMoveEndCommand : PlayerCommand
{
	public override EPlayerCommandType type => EPlayerCommandType.MoveEnd;

	public override void Execute(UnitView entity)
	{
		entity.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent)?.SetSpeedAspect(Vector3.zero);
		Singleton<BattleManager>.Instance.ctrl.cameraCtrl.SetTargetFollowUnit(isFollow: true);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
