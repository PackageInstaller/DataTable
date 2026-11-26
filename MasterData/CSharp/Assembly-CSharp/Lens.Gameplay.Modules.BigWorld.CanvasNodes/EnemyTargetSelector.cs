using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/单位选择")]
[Description("右键查看文档地址。怪物每次满足切换条件后，会从当前的【目标敌人列表】中，以【威胁值】为权重重新选择目标。之后清空【目标敌人列表】\n当敌人目标列表为空时，选择当前玩家操控单位\n该行为会一直处于Running状态")]
[Name("敌方用-单位选择", 0)]
[Icon("GrinHearts", false, "")]
public class EnemyTargetSelector : ActionTask
{
	[Name("刷新目标CD", 0)]
	public float CD = 3f;

	[Name("受到非目标角色攻击时刷新", 0)]
	public bool onDamagedByNotCurTarget;

	[Name("技能完成时刷新", 0)]
	public bool onSkillCastDone;

	private float lastRefreshTime;

	private int lastFrameSkillID;

	[BlackboardOnly]
	[RequiredField]
	public BBParameter<EntityWrap> result;

	private List<(EntityHandle handle, float threat)> m_TreatEntityList = new List<(EntityHandle, float)>();

	protected override void OnExecute()
	{
		if (onDamagedByNotCurTarget)
		{
			entity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Add(OnDamaged);
		}
		lastRefreshTime = CD;
		lastFrameSkillID = -1;
	}

	private void OnDamaged(DamageRecord rec)
	{
		AliveEntity aliveEntity = result.value.entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity != rec.attacker.entity)
		{
			SetTarget();
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		lastRefreshTime += aliveEntity.deltaTimeFrame;
		if (lastRefreshTime > CD)
		{
			lastRefreshTime = 0f;
			SetTarget();
			return;
		}
		if (onSkillCastDone)
		{
			int curSkillId = aliveEntity.data.skillSyncInfo.curSkillId;
			if (curSkillId == -1 && lastFrameSkillID > 0)
			{
				SetTarget();
				lastFrameSkillID = curSkillId;
				return;
			}
			lastFrameSkillID = curSkillId;
		}
		AliveEntity aliveEntity2 = result.value.entity?.GetEntity<AliveEntity>();
		if (aliveEntity2 == null || !aliveEntity2.IsValid())
		{
			if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid())
			{
				lastRefreshTime = 0f;
				SetTarget();
			}
			return;
		}
		if (aliveEntity2.data.aiProperty.isThreatDisabled)
		{
			lastRefreshTime = 0f;
			SetTarget();
			return;
		}
		if (aliveEntity2 is HeroEntity heroEntity && heroEntity != heroEntity.GetPlayer()?.GetEntity<PlayerEntity>().data.controllingEntity?.entity)
		{
			lastRefreshTime = 0f;
			SetTarget();
			return;
		}
		if (aliveEntity2 is MountEntity mountEntity)
		{
			if (mountEntity.data.rider == null || !mountEntity.data.rider.IsValid())
			{
				lastRefreshTime = 0f;
				SetTarget();
				return;
			}
			if (mountEntity.data.rider.GetEntity<AliveEntity>().GetPlayer().GetEntity<PlayerEntity>()
				.data.controllingEntity.entity != mountEntity)
			{
				lastRefreshTime = 0f;
				SetTarget();
				return;
			}
		}
		if (!aliveEntity2.isAlive)
		{
			lastRefreshTime = 0f;
			SetTarget();
		}
	}

	private void SetTarget()
	{
		result.value = Pick();
		if (result.value.entity?.GetEntity<AliveEntity>() != null)
		{
			entity.GetEntity<AliveEntity>().data.aiProperty.SetBehaviorTreeTarget(result.value.entity);
		}
	}

	protected override void OnStop()
	{
		if (onDamagedByNotCurTarget)
		{
			entity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Remove(OnDamaged);
		}
		base.OnStop();
	}

	private bool CheckEntityIsTreat(ulong uuid, out EntityHandle entity)
	{
		entity = EntityManager.GetAliveEntityByUUID(uuid);
		if (entity == null || !entity.IsValid())
		{
			entity = null;
			return false;
		}
		if (entity.GetEntity<AliveEntity>().data.aiProperty.isThreatDisabled)
		{
			entity = null;
			return false;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity is MonsterEntity)
		{
			return !EntityManager.IsEntityDead(aliveEntity.data.entityId);
		}
		if (aliveEntity is PlayerEntity playerEntity)
		{
			AliveEntity aliveEntity2 = playerEntity.data.controllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity2 == null)
			{
				return false;
			}
			if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() && !aliveEntity.data.isMainControl)
			{
				return false;
			}
			if (aliveEntity2.data.aiProperty.isThreatDisabled)
			{
				entity = null;
				return false;
			}
			return !EntityManager.IsEntityDead(playerEntity.data.controllingEntity.GetEntity<AliveEntity>().data.entityId);
		}
		if (aliveEntity.data.aiProperty.isThreatDisabled)
		{
			entity = null;
			return false;
		}
		if (entity.entity.data.entityType == EEntityType.Hero)
		{
			if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() && !aliveEntity.data.isMainControl)
			{
				return false;
			}
			return !EntityManager.IsEntityDead(entity.GetEntity<AliveEntity>().data.entityId);
		}
		MJLog.LogError("不在策划要求的敌人类型中");
		entity = null;
		return false;
	}

	private EntityHandle GetTreatEntity(EntityHandle handle)
	{
		if (handle?.GetEntity<AliveEntity>() is MonsterEntity)
		{
			return handle;
		}
		if (handle?.GetEntity<AliveEntity>() is PlayerEntity playerEntity)
		{
			return playerEntity.data.controllingEntity;
		}
		MJLog.LogError("不在策划要求的敌人类型中");
		return null;
	}

	private EntityWrap Pick()
	{
		m_TreatEntityList.Clear();
		EntityWrap entityWrap = default;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>().data.tauntTarget?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.controlProperty.show && aliveEntity.isAlive)
		{
			entityWrap.entity = entity.GetEntity<AliveEntity>().data.tauntTarget;
			return entityWrap;
		}
		Dictionary<ulong, float> threatTargetsDic = entity.GetEntity<AliveEntity>().data.aiProperty.threatTargetsDic;
		float num = 0f;
		foreach (KeyValuePair<ulong, float> item3 in threatTargetsDic)
		{
			if (CheckEntityIsTreat(item3.Key, out var item))
			{
				m_TreatEntityList.Add((item, item3.Value));
				num += item3.Value;
			}
		}
		float num2 = Random.Range(0f, num);
		for (int i = 0; i < m_TreatEntityList.Count; i++)
		{
			float item2 = m_TreatEntityList.get_Item(i).Item2;
			if (num2 <= item2)
			{
				EntityHandle treatEntity = GetTreatEntity(m_TreatEntityList.get_Item(i).Item1);
				if (treatEntity.GetEntity<AliveEntity>().isAlive)
				{
					entityWrap.entity = treatEntity;
					m_TreatEntityList.Clear();
					return entityWrap;
				}
			}
			num2 -= item2;
		}
		m_TreatEntityList.Clear();
		if (entity.GetEntity<AliveEntity>().data.campType == ECampType.Player)
		{
			foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
			{
				if (allMonster.GetEntity<AliveEntity>().data.campType != ECampType.Player)
				{
					entityWrap.entity = allMonster;
					break;
				}
			}
		}
		else
		{
			entityWrap.entity = EntityManager.ControllingEntity;
		}
		return entityWrap;
	}

	[ContextMenu("关联文档")]
	private void Document()
	{
		Application.OpenURL("https://ooia5293gn.feishu.cn/wiki/wikcnSfoS5mxwB5xdvvB7VrzlJb");
	}
}
