using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Serializable]
[Category("Entity")]
[Name("旋转Entity", 0)]
[Description("旋转entity到一个角度,或注视一个位置")]
public class EntityRotateToAngle : ActionTask
{
	[Name("使用注视模式", 0)]
	public bool isUseLookAt;

	[Name("旋转角度", 0)]
	[ShowIf("m_IsUseLookAtEditor", 0, false)]
	public BBParameter<Vector3> rotate;

	[Name("以Entity表示注视位置", 0)]
	[ShowIf("m_IsUseLookAtEditor", 1, false)]
	public bool isLootAtEntity;

	[Name("注视位置", 0)]
	[ShowIf("m_IsLookAtPosEditor", 1, false)]
	public BBParameter<Vector3> lookAtPos;

	[Name("注视Entity", 0)]
	[Tooltip("仅开始时获取目标Entity位置，不考虑旋转过程中目标Entity位置变动")]
	[ShowIf("m_IsLookAtEntityEditor", 1, false)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> lookAtEntity;

	[Name("需要旋转的Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("是否立即转向", 0)]
	public bool immediateRotate = true;

	[Name("旋转角速度(非Npc模型非英雄有效)", 0)]
	[ShowIf("m_ImmediateRotate", 0, false)]
	public BBParameter<float> angularVelocity = 180f;

	private bool m_NeedDoFSMTurn;

	private bool m_IsUseFSMTurn;

	protected override void OnExecute()
	{
		AliveEntity aliveEntity = targetEntity?.value.entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			aliveEntity = entity?.GetEntity<AliveEntity>();
		}
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			EndAction(success: false);
			return;
		}
		if ((isUseLookAt && (lookAtPos == null || aliveEntity.transform == null)) || (!isUseLookAt && rotate == null))
		{
			EndAction(success: false);
			return;
		}
		if (immediateRotate)
		{
			aliveEntity.SetAngles(GetTargetRotate());
			EndAction();
			return;
		}
		m_IsUseFSMTurn = false;
		if (aliveEntity is WorldEntity worldEntity)
		{
			m_IsUseFSMTurn = worldEntity.data.entityType == EEntityType.NPC && worldEntity.worldData.worldType == EWorldObjectType.Npc;
		}
		else if (aliveEntity is HeroEntity)
		{
			m_IsUseFSMTurn = true;
		}
		if (m_IsUseFSMTurn)
		{
			m_NeedDoFSMTurn = true;
			TryDoFSMTurn();
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (!(entity.entity is AliveEntity aliveEntity))
		{
			EndAction(success: false);
			return;
		}
		if (m_IsUseFSMTurn)
		{
			if (m_NeedDoFSMTurn)
			{
				TryDoFSMTurn();
			}
			if (aliveEntity.state.currentFsmStateType != EFsmStateType.Turn)
			{
				EndAction();
			}
			return;
		}
		Quaternion b = Quaternion.Euler(GetTargetRotate());
		Quaternion rotation = aliveEntity.data.GetRotation();
		float num = Quaternion.Angle(rotation, b);
		if (num < 0.1f)
		{
			EndAction();
			return;
		}
		float t = Mathf.Min(angularVelocity.value * aliveEntity.deltaTimeFrame / num, 1f);
		Quaternion rotation2 = Quaternion.Slerp(rotation, b, t);
		entity.GetEntity<AliveEntity>().SetRotation(rotation2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_NeedDoFSMTurn = false;
		m_IsUseFSMTurn = false;
	}

	private void TryDoFSMTurn()
	{
		Vector3 targetRotate = GetTargetRotate();
		AliveEntity aliveEntity = entity.entity as AliveEntity;
		if (aliveEntity.state.currentFsmStateType != EFsmStateType.Turn)
		{
			m_NeedDoFSMTurn = false;
			Vector3 value = Quaternion.Euler(targetRotate) * Vector3.forward;
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("TargetDirection", value);
			aliveEntity.Transmit(ETransmitType.Turn, commonArgs);
			commonArgs.Free();
		}
	}

	private Vector3 GetTargetRotate()
	{
		if (isUseLookAt)
		{
			AliveEntity aliveEntity = targetEntity?.value.entity?.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				aliveEntity = entity?.GetEntity<AliveEntity>();
			}
			if (aliveEntity == null)
			{
				return Vector3.zero;
			}
			Vector3 position = aliveEntity.transform.position;
			Vector3 vector = lookAtPos.value;
			if (isLootAtEntity)
			{
				AliveEntity aliveEntity2 = lookAtEntity.value.entity?.GetEntity<AliveEntity>();
				if (aliveEntity2 == null)
				{
					return Vector3.zero;
				}
				vector = aliveEntity2.transform.position;
			}
			return Quaternion.LookRotation(vector - position).eulerAngles;
		}
		return rotate.value;
	}
}
