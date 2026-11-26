using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

public class EnemyGroupUnitCreateComponent : AzurUnitCreateComponent
{
	private bool m_IsWaitingMonsterUuids;

	public EnemyGroupUnit enemyGroup => belongObject?.sealedUnit as EnemyGroupUnit;

	public void RecreateEnemyGroupUnit()
	{
		DestroyUnit();
		CreateUnit();
	}

	protected override void OnDispose()
	{
		m_IsWaitingMonsterUuids = false;
		base.OnDispose();
	}

	protected override AzurUnit ProduceUnit()
	{
		if (enemyGroup != null || m_IsWaitingMonsterUuids)
		{
			return null;
		}
		if (belongObject?.belongUnit == null)
		{
			return null;
		}
		CreateEnemyGroup();
		return null;
	}

	protected override void DisposeUnit()
	{
		if (enemyGroup != null)
		{
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(enemyGroup, force: true);
			belongObject.RemoveAllAddedComponentFromSealedUnit();
		}
	}

	protected override void OnInitUnit()
	{
		EnemyGroupUnit enemyGroupUnit = enemyGroup;
		if (enemyGroup != null)
		{
			enemyGroupUnit.SetRunTimeVal("PlayableCreateWorldMapId", belongObject.belongUnit.worldmapId);
			enemyGroupUnit.PropertyVariable.SetRuntimeData("PlayableUnitId", belongObject.belongUnit.id);
			enemyGroupUnit.PropertyVariable.SetRuntimeData("PlayableObjectId", belongObject.id);
			belongObject.AddComponentToSealedUnit<EnemyGroupInstanceComponent>();
			belongObject.AddComponentToSealedUnit<EnemyGroupBattleComponent>();
			belongObject.AddComponentToSealedUnit<EnemyGroupGraphComponent>();
			base.OnInitUnit();
		}
	}

	private void CreateEnemyGroup()
	{
		if (enemyGroup == null && belongObject?.belongUnit?.node != null && belongObject.Cfg != null && !m_IsWaitingMonsterUuids)
		{
			m_IsWaitingMonsterUuids = true;
			belongObject.belongUnit.node.CheckReqMonsterUuids(belongObject.id, OnMonsterUuidReqEnd);
		}
	}

	private void OnMonsterUuidReqEnd()
	{
		if (!m_IsWaitingMonsterUuids)
		{
			return;
		}
		m_IsWaitingMonsterUuids = false;
		if (belongObject?.belongUnit?.node == null || enemyGroup != null)
		{
			return;
		}
		List<ulong> monsterUUids = belongObject.belongUnit.node.GetMonsterUUids(belongObject.id);
		if (monsterUUids == null || monsterUUids.Count == 0)
		{
			MJLog.LogError("[{0}-{1}] CreateEnemyGroup error, uuids is null", belongObject.belongUnit.id, belongObject.id, ELogModule.Playable);
			return;
		}
		PlayableObjectConfig cfg = belongObject.Cfg;
		cfg.dynamicsProperty.GetConfigValue<int>("enemyGroupId", out var value);
		cfg.dynamicsProperty.GetConfigValue<string>("enemyGroupSlotCustomName", out var value2);
		IReadOnlyList<EnemyDisplaySlot> playableEnemyGroupSlots = AzurWorld.EnemyGroupMgr.DataManager.GetPlayableEnemyGroupSlots(value2);
		EnemyGroupCreateArgs enemyGroupCreateArgs = ClassManager.Get<EnemyGroupCreateArgs>();
		enemyGroupCreateArgs.position = cfg.bornPos + belongObject.belongUnit.Pos;
		enemyGroupCreateArgs.rotation = cfg.bornRot;
		enemyGroupCreateArgs.groupID = value;
		enemyGroupCreateArgs.slots = playableEnemyGroupSlots;
		enemyGroupCreateArgs.worldID = AzurWorld.Instance.CurWorldId;
		enemyGroupCreateArgs.aoiRange = belongObject.belongUnit.Config.aoiRange;
		enemyGroupCreateArgs.spawnerID = cfg.spawnerId;
		enemyGroupCreateArgs.isLocalDirectCreate = true;
		FightObjType objType = FightObjType.FONone;
		int containerObjID = 0;
		foreach (ulong item in monsterUUids)
		{
			int index = 0;
			EntityManager.ConvertUUID2WorldObjInfo(item, ref objType, ref containerObjID, ref index);
			if (enemyGroupCreateArgs.objType != FightObjType.FONone && enemyGroupCreateArgs.objType != objType)
			{
				MJLog.LogError("列表里存在类型不同的uuid");
			}
			if (enemyGroupCreateArgs.objID != 0 && enemyGroupCreateArgs.objID != containerObjID)
			{
				MJLog.LogError("列表里存在objID不同的uuid");
			}
			enemyGroupCreateArgs.objType = objType;
			enemyGroupCreateArgs.objID = containerObjID;
		}
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.CreateEnemyGroupUnit(enemyGroupCreateArgs);
		if (enemyGroupUnit != null)
		{
			enemyGroupUnit.BattleContext.NeedShowLastDeadAnim = true;
		}
		else
		{
			MJLog.LogError("【玩法子对象】创建对应EnemyGroupUnit失败!玩法id:{0},子对象id:{1},enemyGroupId:{2}", belongObject.belongUnit.id, belongObject.id, value, ELogModule.Playable);
		}
		ClassManager.Free(enemyGroupCreateArgs);
		InitUnit(enemyGroupUnit);
	}
}
