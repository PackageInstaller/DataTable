using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerMoveStartCommand : PlayerCommand
{
	public Vector2 dir = Vector2.zero;

	public override EPlayerCommandType type => EPlayerCommandType.MoveStart;

	public void Initialize(Vector2 dir)
	{
		this.dir = dir;
	}

	public override void Execute(UnitView entity)
	{
		BattleCameraController cameraCtrl = Singleton<BattleManager>.Instance.ctrl.cameraCtrl;
		Vector3 speedAspect = BattleClientUtil.ScreenDirToWorld(cameraCtrl.GetCameraRotation(), dir);
		cameraCtrl.SetTargetFollowUnit(dir.y >= 0f || 0f - Math.Abs(dir.x) < dir.y);
		CustomPropertyViewComponent component = entity.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent);
		BattleMoveComponent component2 = entity.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent);
		if (component == null || !component.GetProperty<bool>(ECustomProperty.ForbidInputMove))
		{
			component2.SetSpeedAspect(speedAspect);
		}
	}

	public override void OnReset()
	{
		dir = Vector2.zero;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
