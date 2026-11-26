using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupBattleState : EnemyGroupBaseState
{
	private int m_CurrentControllingID;

	private bool needEscapeCheck;

	private float m_CheckLeaveRadiusSquare;

	private float m_CheckLeaveHeight;

	private float m_CheckForceLeaveRadiusSquare;

	private float m_CheckLeaveHeightForce;

	private float lastEnterBattleCheckTime;

	private Dictionary<FightSetInfo, float> m_LeaveBattlePassTime => BattleContext.LeaveBattlePassTimeDict;

	private Dictionary<FightSetInfo, float> m_ForceLeaveBattlePassTime => BattleContext.ForceLeaveBattlePassTimeDict;

	protected override void OnEnter()
	{
		InitLeaveBattleCondition();
		AddBattleListener();
		base.OnEnter();
		if (BelongGroup.IsObjectControled)
		{
			AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(BelongGroup.UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterX, BattleContext.BattleCenterPos.x);
			AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(BelongGroup.UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterY, BattleContext.BattleCenterPos.y);
			AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(BelongGroup.UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterZ, BattleContext.BattleCenterPos.z);
		}
	}

	protected override void OnLeave(bool force)
	{
		RemoveBattleListener();
		m_LeaveBattlePassTime.Clear();
		m_ForceLeaveBattlePassTime.Clear();
		base.OnLeave(force);
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		CheckLeaveBattle(deltaTime);
		CheckEnterBattle(deltaTime);
	}

	public override bool NeedUpdate()
	{
		return true;
	}

	public override void OnReset()
	{
		base.OnReset();
		RemoveBattleListener();
	}

	private void AddBattleListener()
	{
		RemoveBattleListener();
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Add(OnControllingEntitySwitch);
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnEntityHrtSync, OnSomeOneHurt);
	}

	private void RemoveBattleListener()
	{
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnEntityHrtSync, OnSomeOneHurt);
	}

	private void InitLeaveBattleCondition()
	{
		if (BelongGroup == null)
		{
			return;
		}
		int num = 0;
		float num2 = 0f;
		float num3 = 0f;
		Vector3 vector = Vector3.zero;
		float num4 = 0f;
		for (int i = 0; i < BelongGroup.MaxEnemyCount; i++)
		{
			EntityHandle entity = EntityManager.GetEntity(BelongGroup.GetEntityIDByEnemyIndex(i));
			if (entity != null && entity.entity != null && entity.entity is MonsterEntity { isAlive: not false } monsterEntity)
			{
				num++;
				float floatProperty = monsterEntity.data.worldProperty.GetFloatProperty("chaseRadius");
				float floatProperty2 = monsterEntity.data.worldProperty.GetFloatProperty("chaseHeight");
				num2 = Mathf.Max(floatProperty, num2);
				num3 = Mathf.Max(floatProperty2, num3);
				vector += monsterEntity.data.transform.position;
				if (monsterEntity.data.worldProperty != null)
				{
					num4 = Mathf.Max(monsterEntity.data.worldProperty.GetFloatProperty("leaveBattleTime"), num4);
				}
			}
		}
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(BelongGroup.GroupID);
		if (data != null && data.battleRadius > 0)
		{
			num2 = (float)data.battleRadius + 0.1f;
			num3 = (float)data.battleRadius + 1f;
			vector = BelongGroup.GroupCenter;
			num = 1;
		}
		if ((double)num3 < 0.5 * (double)num2)
		{
			num3 = 0.5f * num2;
		}
		BattleContext.CheckLeaveRadius = num2;
		BattleContext.CheckLeaveHeight = num3;
		m_CheckLeaveRadiusSquare = num2 * num2;
		m_CheckForceLeaveRadiusSquare = (BattleConfigManager.Data.forceLeaveBattleRadius + num2) * (BattleConfigManager.Data.forceLeaveBattleRadius + num2);
		m_CheckLeaveHeight = num3;
		m_CheckLeaveHeightForce = BattleConfigManager.Data.forceLeaveBattleRadius + num3;
		BattleContext.BattleCenterPos = ((num > 0) ? (vector / num) : BelongGroup.GroupCenter);
		BattleContext.LeaveBattleNeedTime = num4;
		m_LeaveBattlePassTime.Clear();
		m_ForceLeaveBattlePassTime.Clear();
	}

	public void CheckLeaveBattle(float deltaTime)
	{
		if (BelongGroup == null || BelongGroup.IsWaitingLeaveBattle || (BelongGroup.PropertyVariable.GetRuntimeValue<bool>("ForbidLeaveBattle", out var value) & value) || !BelongGroup.IsObjectControled)
		{
			return;
		}
		if (EnemyGroupManager.ENEMY_MAX_COUNT > 0 && BelongGroup.IsAllEnemyEntityRemovedOrDead())
		{
			WorldHelper.RequestExitBattleWithAll(BelongGroup.FightSetInfo);
		}
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.entity.state.GetCurrentStateType() == EFsmStateType.PetCatch)
		{
			return;
		}
		List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(BelongGroup.FightSetInfo);
		if (enemyList == null)
		{
			return;
		}
		for (int num = enemyList.Count - 1; num >= 0; num--)
		{
			FightSetInfo fightSetInfo = enemyList.get_Item(num);
			bool flag = false;
			bool flag2 = false;
			if (fightSetInfo.BattleRelationSetType == EBattleRelationSetType.Player)
			{
				EntityHandle entityHandle = (AzurWorld.playerMgr.playerDataCenter.GetPlayerData((uint)fightSetInfo.UUID)?.playerEntity?.GetEntity<PlayerEntity>())?.data.controllingEntity;
				if (entityHandle != null)
				{
					if (CheckForceLeaveRadius(entityHandle.entity.transform.position))
					{
						flag = true;
						flag2 = true;
					}
					else if (CheckLeaveBattleRadius(entityHandle.entity.transform.position))
					{
						flag2 = true;
					}
				}
				else
				{
					flag = true;
					flag2 = true;
				}
			}
			else
			{
				EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(fightSetInfo.UUID);
				if (enemyGroupUnit != null)
				{
					flag = true;
					flag2 = true;
					foreach (EnemyUnit enemyUnit in enemyGroupUnit.GetEnemyUnitList())
					{
						if (enemyUnit.Entity != null && enemyUnit.Entity.entity != null)
						{
							if (!CheckLeaveBattleRadius(enemyUnit.Entity.entity.transform.position))
							{
								flag = false;
								flag2 = false;
							}
							else if (!CheckForceLeaveRadius(enemyUnit.Entity.entity.transform.position))
							{
								flag = false;
							}
						}
					}
				}
				else
				{
					flag = true;
					flag2 = true;
				}
			}
			if (flag)
			{
				TryExitBattleWith(fightSetInfo, force: true);
				m_ForceLeaveBattlePassTime.get_Item(fightSetInfo) += deltaTime;
				m_LeaveBattlePassTime.get_Item(fightSetInfo) += deltaTime;
			}
			else if (flag2)
			{
				TryExitBattleWith(fightSetInfo, force: false);
				m_ForceLeaveBattlePassTime.set_Item(fightSetInfo, 0f);
				m_LeaveBattlePassTime.get_Item(fightSetInfo) += deltaTime;
			}
			else
			{
				m_ForceLeaveBattlePassTime.set_Item(fightSetInfo, 0f);
				m_LeaveBattlePassTime.set_Item(fightSetInfo, 0f);
			}
		}
	}

	private bool CheckLeaveBattleRadius(Vector3 targetPos)
	{
		Vector3 vec = targetPos - BattleContext.BattleCenterPos;
		if ((m_CheckLeaveRadiusSquare > 0f && vec.toXZ().sqrMagnitude > m_CheckLeaveRadiusSquare) || (m_CheckLeaveHeight > 0f && Mathf.Abs(vec.y) > m_CheckLeaveHeight))
		{
			return true;
		}
		return false;
	}

	private bool CheckForceLeaveRadius(Vector3 targetPos)
	{
		Vector3 vec = targetPos - BattleContext.BattleCenterPos;
		if ((m_CheckForceLeaveRadiusSquare > 0f && vec.toXZ().sqrMagnitude > m_CheckForceLeaveRadiusSquare) || (m_CheckLeaveHeightForce > 0f && Mathf.Abs(vec.y) > m_CheckLeaveHeightForce))
		{
			return true;
		}
		return false;
	}

	private void TryExitBattleWith(FightSetInfo fightSetInfo, bool force)
	{
		if (!m_ForceLeaveBattlePassTime.TryGetValue(fightSetInfo, out var value))
		{
			value = 0f;
			m_ForceLeaveBattlePassTime.set_Item(fightSetInfo, value);
		}
		if (!m_LeaveBattlePassTime.TryGetValue(fightSetInfo, out var value2))
		{
			value2 = 0f;
			m_LeaveBattlePassTime.set_Item(fightSetInfo, value2);
		}
		if ((!force) ? (value2 >= BattleContext.LeaveBattleNeedTime) : (value >= BattleConfigManager.Data.forceLeaveBattleTime))
		{
			WorldHelper.RequestExitBattle(BelongGroup.FightSetInfo, fightSetInfo);
		}
	}

	private void CheckEnterBattle(float dtime)
	{
		if (BelongGroup != null && BelongGroup.IsObjectControled && !(TimeManager.globalTime - lastEnterBattleCheckTime < 1.2f))
		{
			lastEnterBattleCheckTime = TimeManager.globalTime;
			BelongGroup.TryEnterBattleWithAround();
		}
	}

	private void OnControllingEntitySwitch(EntityHandle lastEntity, EntityHandle nextEntity)
	{
	}

	private void OnSomeOneHurt(EServiceEvent id, VarList args)
	{
		ulong uuid = args.GetUlong(0);
		ulong uuid2 = args.GetUlong(1);
		args.GetInt(2);
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uuid);
		EntityHandle aliveEntityByUUID2 = EntityManager.GetAliveEntityByUUID(uuid2);
		if (aliveEntityByUUID != null && aliveEntityByUUID2 != null)
		{
			FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(aliveEntityByUUID);
			FightSetInfo fightSetInfoByEntity2 = BattleRelationUtil.GetFightSetInfoByEntity(aliveEntityByUUID2);
			if (fightSetInfoByEntity == BelongGroup.FightSetInfo)
			{
				BelongGroup.BattleContext.ResetBattleLeaveTime(fightSetInfoByEntity2);
			}
			else if (fightSetInfoByEntity2 == BelongGroup.FightSetInfo)
			{
				BelongGroup.BattleContext.ResetBattleLeaveTime(fightSetInfoByEntity);
			}
		}
	}
}
