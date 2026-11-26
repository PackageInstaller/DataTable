using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("判断跟随者是否起飞", 0)]
[Category("Entity/LSA/Follow")]
public class JudgeFollowerMoveType : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> CheckTarget;

	[BlackboardOnly]
	[Name("着陆点", 0)]
	public BBParameter<Vector3> LandPos = Vector3.zero;

	[BlackboardOnly]
	[Name("空到地/水", 0)]
	public BBParameter<CheckEntityIsChangeMoveType.MoveTypeTransition> MoveTypeTrans = CheckEntityIsChangeMoveType.MoveTypeTransition.None;

	[BlackboardOnly]
	[Name("是否空中寻路，不是就是两栖寻路", 0)]
	public BBParameter<bool> FindPathInAir = false;

	[BlackboardOnly]
	[Name("跟随目标点", 0)]
	public BBParameter<Vector3> TargetPos = Vector3.zero;

	[BlackboardOnly]
	[Name("当前跟随目标的移动方式", 0)]
	public BBParameter<ControlProperty.EMoveType> TargetCurMoveType = ControlProperty.EMoveType.None;

	protected override bool OnCheck()
	{
		ControlProperty.EMoveType currentMoveType = entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType;
		bool flag = entity.GetEntity<AliveEntity>().data.controlProperty.UnderControl() || entity.GetEntity<AliveEntity>().data.controlProperty.inWeakState || entity.GetEntity<AliveEntity>().data.controlProperty.inLittleWeakState;
		if (currentMoveType != ControlProperty.EMoveType.None && !flag)
		{
			switch (currentMoveType)
			{
			case ControlProperty.EMoveType.Ground:
			{
				if (TargetCurMoveType.value == ControlProperty.EMoveType.Air || TargetCurMoveType.value == ControlProperty.EMoveType.Glide || TargetCurMoveType.value == ControlProperty.EMoveType.HookAir)
				{
					if (entity.GetEntity<AliveEntity>().data.controlProperty.CanAir)
					{
						return true;
					}
					AliveEntity aliveEntity4 = CheckTarget.value.entity.GetEntity<AliveEntity>();
					if (aliveEntity4 != null)
					{
						Vector3 pos = aliveEntity4.transform.position;
						AirToGroundWaterPos(ref pos);
						TargetPos.value = pos;
						FindPathInAir.value = false;
					}
					return false;
				}
				if (TargetCurMoveType.value == ControlProperty.EMoveType.WaterSurface && !entity.GetEntity<AliveEntity>().data.controlProperty.CanWaterSurface && entity.GetEntity<AliveEntity>().data.controlProperty.CanAir)
				{
					return true;
				}
				AliveEntity aliveEntity5 = CheckTarget.value.entity?.GetEntity<AliveEntity>();
				if (aliveEntity5 != null)
				{
					Vector3 position4 = aliveEntity5.transform.position;
					TargetPos.value = position4;
					FindPathInAir.value = false;
				}
				return false;
			}
			case ControlProperty.EMoveType.WaterSurface:
			{
				if (TargetCurMoveType.value == ControlProperty.EMoveType.Air || TargetCurMoveType.value == ControlProperty.EMoveType.Glide || TargetCurMoveType.value == ControlProperty.EMoveType.HookAir)
				{
					if (entity.GetEntity<AliveEntity>().data.controlProperty.CanAir)
					{
						return true;
					}
					AliveEntity aliveEntity6 = CheckTarget.value.entity?.GetEntity<AliveEntity>();
					if (aliveEntity6 != null)
					{
						Vector3 pos2 = aliveEntity6.transform.position;
						AirToGroundWaterPos(ref pos2);
						TargetPos.value = pos2;
						FindPathInAir.value = false;
					}
					return false;
				}
				if (TargetCurMoveType.value == ControlProperty.EMoveType.Ground && !entity.GetEntity<AliveEntity>().data.controlProperty.CanGround && entity.GetEntity<AliveEntity>().data.controlProperty.CanAir)
				{
					return true;
				}
				AliveEntity aliveEntity7 = CheckTarget.value.entity?.GetEntity<AliveEntity>();
				if (aliveEntity7 != null)
				{
					Vector3 position5 = aliveEntity7.transform.position;
					TargetPos.value = position5;
					FindPathInAir.value = false;
				}
				return false;
			}
			case ControlProperty.EMoveType.Air:
				if (TargetCurMoveType.value == ControlProperty.EMoveType.WaterSurface)
				{
					if (entity.GetEntity<AliveEntity>().data.controlProperty.CanWaterSurface && MoveTypeTrans.value == CheckEntityIsChangeMoveType.MoveTypeTransition.AirToWater && LandPos.value != Vector3.zero)
					{
						Vector3 value = LandPos.value;
						entity.GetEntity<AliveEntity>().data.aiProperty.LandPos = value;
						entity.GetEntity<AliveEntity>().data.aiProperty.LandType = CheckEntityIsChangeMoveType.MoveTypeTransition.AirToWater;
						LandPos.value = Vector3.zero;
					}
					else
					{
						AliveEntity aliveEntity = CheckTarget.value.entity?.GetEntity<AliveEntity>();
						if (aliveEntity != null)
						{
							Vector3 position = aliveEntity.transform.position;
							TargetPos.value = position;
						}
					}
				}
				else if (TargetCurMoveType.value == ControlProperty.EMoveType.Ground && MoveTypeTrans.value == CheckEntityIsChangeMoveType.MoveTypeTransition.AirToGround && LandPos.value != Vector3.zero)
				{
					if (entity.GetEntity<AliveEntity>().data.controlProperty.CanGround)
					{
						Vector3 value2 = LandPos.value;
						entity.GetEntity<AliveEntity>().data.aiProperty.LandPos = value2;
						entity.GetEntity<AliveEntity>().data.aiProperty.LandType = CheckEntityIsChangeMoveType.MoveTypeTransition.AirToGround;
						LandPos.value = Vector3.zero;
					}
					else
					{
						AliveEntity aliveEntity2 = CheckTarget.value.entity?.GetEntity<AliveEntity>();
						if (aliveEntity2 != null)
						{
							Vector3 position2 = aliveEntity2.transform.position;
							TargetPos.value = position2;
						}
					}
				}
				else if (TargetCurMoveType.value == ControlProperty.EMoveType.Air || TargetCurMoveType.value == ControlProperty.EMoveType.Glide || TargetCurMoveType.value == ControlProperty.EMoveType.HookAir)
				{
					if (entity.GetEntity<AliveEntity>().data.aiProperty.LandPos != Vector3.zero)
					{
						entity.GetEntity<AliveEntity>().data.aiProperty.LandPos = Vector3.zero;
					}
					entity.GetEntity<AliveEntity>().data.aiProperty.LandType = CheckEntityIsChangeMoveType.MoveTypeTransition.None;
					AliveEntity aliveEntity3 = CheckTarget.value.entity.GetEntity<AliveEntity>();
					if (aliveEntity3 != null)
					{
						Vector3 position3 = aliveEntity3.transform.position;
						TargetPos.value = position3;
					}
				}
				FindPathInAir.value = true;
				break;
			}
		}
		return false;
	}

	private void AirToGroundWaterPos(ref Vector3 pos)
	{
		WorldSceneManager.GetPositionHeight(pos, out var height, out var waterDepth);
		if (height > float.MinValue)
		{
			float num = height;
			if (waterDepth > float.MinValue)
			{
				num += waterDepth;
			}
			pos.y = num;
		}
	}
}
