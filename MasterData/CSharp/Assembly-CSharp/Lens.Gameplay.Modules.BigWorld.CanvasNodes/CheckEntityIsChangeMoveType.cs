using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("当移动类型（海陆空）发生改变时", 0)]
[Category("Entity/LSA/Follow")]
public class CheckEntityIsChangeMoveType : ActionTask
{
	public enum MoveTypeTransition
	{
		None,
		AirToGround,
		AirToWater,
		GroundToAir,
		GroundToWater,
		WaterToAir,
		WaterToGround
	}

	[BlackboardOnly]
	public BBParameter<EntityWrap> CheckTarget;

	[BlackboardOnly]
	[Name("空到地/水", 0)]
	public BBParameter<MoveTypeTransition> MoveTypeTrans = MoveTypeTransition.None;

	[BlackboardOnly]
	[Name("移动方式切换时的位置", 0)]
	public BBParameter<Vector3> MoveTypeTransRecordPos = Vector3.zero;

	[BlackboardOnly]
	[Name("当前指定Entity的移动方式", 0)]
	public BBParameter<ControlProperty.EMoveType> CurMoveType = ControlProperty.EMoveType.None;

	private ControlProperty.EMoveType LastMoveType;

	protected override void OnExecute()
	{
		base.OnExecute();
		LastMoveType = ControlProperty.EMoveType.None;
	}

	protected override void OnUpdate()
	{
		AliveEntity aliveEntity = CheckTarget.value.entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.state == null)
		{
			return;
		}
		ControlProperty.EMoveType eMoveType = ControlProperty.EMoveType.None;
		if (aliveEntity.state.Jump() && LastMoveType != ControlProperty.EMoveType.None)
		{
			eMoveType = LastMoveType;
		}
		else
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.entity.data.entityType == EEntityType.Hero && aliveEntity.data.entityType == EEntityType.Hero)
			{
				eMoveType = ((!aliveEntity.state.IsSwimming()) ? ControlProperty.EMoveType.Ground : ControlProperty.EMoveType.WaterSurface);
			}
			else
			{
				EntityHandle controllingEntity2 = EntityManager.ControllingEntity;
				if (controllingEntity2 != null && controllingEntity2.entity.data.entityType == EEntityType.Mount)
				{
					eMoveType = EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType;
				}
			}
		}
		if (LastMoveType != ControlProperty.EMoveType.None && LastMoveType != eMoveType)
		{
			if ((LastMoveType == ControlProperty.EMoveType.Air || LastMoveType == ControlProperty.EMoveType.Glide || LastMoveType == ControlProperty.EMoveType.HookAir) && eMoveType == ControlProperty.EMoveType.Ground)
			{
				MoveTypeTrans.value = MoveTypeTransition.AirToGround;
				MoveTypeTransRecordPos.value = aliveEntity.transform.position;
			}
			else if ((LastMoveType == ControlProperty.EMoveType.Air || LastMoveType == ControlProperty.EMoveType.Glide || LastMoveType == ControlProperty.EMoveType.HookAir) && eMoveType == ControlProperty.EMoveType.WaterSurface)
			{
				MoveTypeTrans.value = MoveTypeTransition.AirToWater;
				MoveTypeTransRecordPos.value = aliveEntity.transform.position;
			}
		}
		CurMoveType.value = eMoveType;
		LastMoveType = eMoveType;
	}

	protected override void OnStop(bool interrupted)
	{
	}

	public override void OnDrawGizmosSelected()
	{
	}
}
