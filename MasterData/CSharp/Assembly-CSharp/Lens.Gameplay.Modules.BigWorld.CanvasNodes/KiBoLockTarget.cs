using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Pathfinding;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("奇波自身拥有一个圆形的索敌范围,选择最近的敌方作为攻击目标,找到目标返回成功,否则失败,嘲讽>范围>仇恨")]
[Name("奇波对战索敌", 0)]
public class KiBoLockTarget : ConditionTask
{
	public enum KiboLockTargetType
	{
		[InspectorName("行进")]
		Advance,
		[InspectorName("固守")]
		Adhere
	}

	[Name("索敌类型", 0)]
	public KiboLockTargetType lockType;

	[Name("固守AI出生点", 0)]
	[ShowIf("lockType", 1, false)]
	[BlackboardOnly]
	public BBParameter<Vector3> bornPos;

	[Name("固守AI出生朝向", 0)]
	[ShowIf("lockType", 1, false)]
	[BlackboardOnly]
	public BBParameter<Vector3> bornRot;

	[Name("开启嘲讽", 0)]
	public BBParameter<bool> isTaunt;

	[Name("开启仇恨", 0)]
	public BBParameter<bool> isHatred;

	[Name("索敌结果", 0)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> result;

	[Name("脱索时间", 0)]
	public BBParameter<float> freeTargetTime = 0.5f;

	[Name("索敌范围", 0)]
	public BBParameter<float> lockRange = 0f;

	[Name("脱索范围", 0)]
	public BBParameter<float> loseRange = 0f;

	private List<EntityHandle> kibos;

	private float freeTargetTimer;

	private float m_resetCheckTimer = 0.5f;

	private float m_resetCheckTime = 0.5f;

	private NavmeshCut navmeshCut;

	private static bool IsValidLockTarget(AliveEntity targetEntity)
	{
		if (targetEntity == null || !targetEntity.IsValid() || targetEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (targetEntity.data.entityType == EEntityType.KiBo && targetEntity.data.kiBoCardProperty.state != KiBoCardProperty.State.Battle)
		{
			return false;
		}
		return true;
	}

	private void OpenNavemeshCut()
	{
		if (lockType != KiboLockTargetType.Adhere)
		{
			return;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if ((Object)(object)navmeshCut == null)
		{
			navmeshCut = aliveEntity.data.transform.gameObject.AddComponent<NavmeshCut>();
			if (aliveEntity.model is ICollider collider)
			{
				CapsuleCollider capsuleCollider = collider.GetCollider(null) as CapsuleCollider;
				navmeshCut.center = capsuleCollider.center;
				navmeshCut.type = NavmeshCut.MeshType.Capsule;
				navmeshCut.useRotationAndScale = true;
				navmeshCut.circleRadius = aliveEntity.characterMovement.radius;
				navmeshCut.height = aliveEntity.characterMovement.height;
			}
		}
		if (Mathf.Approximately(aliveEntity.data.moveProperty.CurMoveSpeed, 0f) && aliveEntity.state.currentFsmStateType == EFsmStateType.EngageIdle)
		{
			((Behaviour)(object)navmeshCut).enabled = true;
			aliveEntity.data.aiProperty.isOpenNavmeshCut = true;
		}
		else
		{
			((Behaviour)(object)navmeshCut).enabled = false;
			aliveEntity.data.aiProperty.isOpenNavmeshCut = false;
		}
	}

	protected override bool OnCheck()
	{
		OpenNavemeshCut();
		AliveEntity targetEntity = result.value.entity?.GetEntity<AliveEntity>();
		m_resetCheckTimer += Time.fixedDeltaTime;
		if (m_resetCheckTimer < m_resetCheckTime && IsValidLockTarget(targetEntity))
		{
			return true;
		}
		m_resetCheckTimer = 0f;
		if (isTaunt.value)
		{
			targetEntity = base.entity?.GetEntity<AliveEntity>().data.tauntTarget?.GetEntity<AliveEntity>();
			if (targetEntity != null && targetEntity.data.controlProperty.show && targetEntity.isAlive)
			{
				EntityWrap value = new EntityWrap
				{
					entity = base.entity.GetEntity<AliveEntity>().data.tauntTarget
				};
				result.value = value;
				freeTargetTimer = TimeManager.globalTime;
				return true;
			}
		}
		float num = lockRange.value * lockRange.value;
		float num2 = loseRange.value * loseRange.value;
		BaseData data = base.entity.entity.data;
		if (data.entityType == EEntityType.KiBo && base.entity.entity is KiBoEntity)
		{
			KiBoData kiBoData = data as KiBoData;
			num = kiBoData.config.aimRange.get_Item(0) * kiBoData.config.aimRange.get_Item(0);
			num2 = kiBoData.config.aimRange.get_Item(1) * kiBoData.config.aimRange.get_Item(1);
			if (lockType == KiboLockTargetType.Adhere)
			{
				bornPos.value = kiBoData.KiboBornPosition;
				bornRot.value = Quaternion.ToEulerAngles(kiBoData.KiboBornRotation);
			}
		}
		else if (base.entity.entity.data.entityType == EEntityType.DefenseTower || base.entity.entity.data.entityType == EEntityType.BaseTower)
		{
			TowerData towerData = data as TowerData;
			num = towerData.config.aimRange.get_Item(0) * towerData.config.aimRange.get_Item(0);
			num2 = towerData.config.aimRange.get_Item(1) * towerData.config.aimRange.get_Item(1);
		}
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(data.campType, ETargetType.Enemy);
		if (kibos == null)
		{
			kibos = new List<EntityHandle>();
		}
		else
		{
			kibos.Clear();
		}
		EntityManager.GetKiBoList(targetCampType, kibos, filterCard: true);
		if (kibos.Count <= 0)
		{
			return false;
		}
		float num3 = 0f;
		AliveEntity aliveEntity = null;
		AliveEntity aliveEntity2 = LockUtility.GetKiBoLockSearchTarget(base.entity, kibos)?.GetEntity<AliveEntity>();
		if (aliveEntity2 == null && !base.entity.GetEntity<AliveEntity>().data.aiProperty.onlyLockSelect)
		{
			Entity entity = result.value.entity?.entity;
			Vector3 vector = data.transform.position;
			if (lockType == KiboLockTargetType.Adhere)
			{
				vector = bornPos.value;
			}
			num3 = float.MaxValue;
			int count = kibos.Count;
			for (int i = 0; i < count; i++)
			{
				AliveEntity aliveEntity3 = kibos.get_Item(i).GetEntity<AliveEntity>();
				if (aliveEntity3.data.aliveState != EEntityAliveState.Alive)
				{
					continue;
				}
				float num4 = Vector3.SqrMagnitude(aliveEntity3.data.transform.position - vector);
				if (aliveEntity3.data.entityType == EEntityType.BaseTower && base.entity.entity.data.entityType == EEntityType.KiBoBoss && num4 <= num)
				{
					aliveEntity = aliveEntity3;
					if (num4 < num3)
					{
						num3 = num4;
					}
					continue;
				}
				if (aliveEntity3.data.entityType != EEntityType.DefenseTower && aliveEntity3.data.entityType != EEntityType.BaseTower && entity != null && aliveEntity3 == entity && num4 <= num2)
				{
					freeTargetTimer = TimeManager.globalTime;
					return true;
				}
				if (num4 <= num && num4 < num3)
				{
					num3 = num4;
					aliveEntity2 = aliveEntity3;
				}
			}
		}
		if (aliveEntity2 == null && isHatred.value)
		{
			Dictionary<ulong, float> threatTargetsDic = base.entity.GetEntity<AliveEntity>().data.aiProperty.threatTargetsDic;
			ulong num5 = 0uL;
			float num6 = -1f;
			foreach (KeyValuePair<ulong, float> item in threatTargetsDic)
			{
				ulong key = item.Key;
				float value2 = item.Value;
				if (value2 > num6)
				{
					num6 = value2;
					num5 = key;
				}
			}
			if (num5 != 0L)
			{
				aliveEntity2 = EntityManager.GetAliveEntityByUUID(num5)?.GetEntity<AliveEntity>();
			}
		}
		if (base.entity.entity.data.entityType == EEntityType.KiBoBoss && aliveEntity2 == null && aliveEntity != null)
		{
			aliveEntity2 = aliveEntity;
		}
		EntityWrap value3;
		if (num3 < float.MaxValue && aliveEntity2 != null)
		{
			value3 = new EntityWrap
			{
				entity = aliveEntity2.BindHandle
			};
			result.value = value3;
			freeTargetTimer = TimeManager.globalTime;
			return true;
		}
		if (TimeManager.globalTime - freeTargetTimer < freeTargetTime.value && IsValidLockTarget(result.value.entity?.GetEntity<AliveEntity>()))
		{
			return true;
		}
		value3 = new EntityWrap
		{
			entity = null
		};
		result.value = value3;
		freeTargetTimer = TimeManager.globalTime;
		return false;
	}
}
