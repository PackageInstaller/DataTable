using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleFieldUtility
{
	public static float GetProtectBattleRadius(Vector3 mainMonsterPos)
	{
		Vector3 position = EntityManager.ControllingEntity.entity.data.transform.position;
		float num = Vector3.Distance(GetStartBattleFieldCenter(mainMonsterPos), position) + 5f;
		return (num < BattleConfigManager.Data.battleFieldRadius) ? BattleConfigManager.Data.battleFieldRadius : num;
	}

	public static float GetStartBattleFieldRadius(Vector3 mainMonsterPos, int groupConfigId)
	{
		Vector3 position = EntityManager.ControllingEntity.entity.data.transform.position;
		int battleRadius = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(groupConfigId).battleRadius;
		return GetStartBattleFieldRadius(mainMonsterPos, position, battleRadius);
	}

	public static bool TryGetStartBattleFieldRadius(Vector3 mainMonsterPos, int groupConfigId, out float radius)
	{
		radius = 0f;
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity?.data == null || playerEntity.data.UUID != AzurWorld.playerMgr.myPlayerId)
		{
			return false;
		}
		RelativeTransform relativeTransform = (playerEntity.data.controllingEntity?.GetEntity<AliveEntity>())?.data?.transform;
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(groupConfigId);
		if (relativeTransform == null || data == null || BattleConfigManager.Data == null)
		{
			return false;
		}
		radius = GetStartBattleFieldRadius(mainMonsterPos, relativeTransform.position, data.battleRadius);
		return true;
	}

	private static float GetStartBattleFieldRadius(Vector3 mainMonsterPos, Vector3 playerPos, float configRadius)
	{
		float num = Vector3.Distance((mainMonsterPos + playerPos) * 0.5f, playerPos) + 5f;
		num = ((num < BattleConfigManager.Data.battleFieldRadius) ? BattleConfigManager.Data.battleFieldRadius : num);
		if (configRadius == 0f)
		{
			return num;
		}
		return (num < configRadius) ? configRadius : num;
	}

	public static Vector3 GetStartBattleFieldCenter(Vector3 mainMonsterPos)
	{
		Vector3 position = EntityManager.ControllingEntity.entity.data.transform.position;
		return (mainMonsterPos + position) * 0.5f;
	}

	public static void StartDebugBattle()
	{
		bool hasNoMain = EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid();
		BattleSimulatorManager.instance.isNoMainControl = hasNoMain;
		if (BattleSimulatorManager.instance.isNoTeam)
		{
			DoFsmBattleField();
			return;
		}
		if (BattleSimulatorManager.instance.battleTeam.currentTeam.Values.Count <= 0)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", "目前没有编队，请先配置编队。");
			return;
		}
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, StartDebugBattleNoTeam);
		SimulatorPlayerUnitAdapter simulatorPlayerUnitAdapter = AzurWorld.playerMgr.myPlayerUnitAdapter as SimulatorPlayerUnitAdapter;
		simulatorPlayerUnitAdapter.isCustom = true;
		foreach (TeamHeroData value in BattleSimulatorManager.instance.battleTeam.currentTeam.Values)
		{
			if (value.weaponSkinId == 0)
			{
				continue;
			}
			foreach (FormationHero value2 in AzurWorld.playerMgr.myPlayerData.formationHeroes.Values)
			{
				value2.ClearPetEntity();
				value2.ClearHeroEntity();
			}
			break;
		}
		Vector3 pos = ((!hasNoMain) ? EntityManager.ControllingEntity.entity.data.GetPosition() : Vector3.zero);
		simulatorPlayerUnitAdapter.SwitchToFormationMainControl(() =>
		{
			if (!hasNoMain)
			{
				EntityManager.ControllingEntity.entity.data.SetPosition(pos);
			}
		}, isForce: true);
	}

	private static void StartDebugBattleNoTeam(EPlayerEvent id, VarList args)
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, StartDebugBattleNoTeam);
		DoFsmBattleField();
	}

	private static void DoFsmBattleField(Action<BattleFieldEntity> callback = null)
	{
		BattleManager.CreateBattleFieldEntity(new EntityManager.CreateBattleFieldData
		{
			battleType = EBattleType.DebugBattle
		}, (EntityHandle handle) =>
		{
			BattleFieldEntity entity = handle.GetEntity<BattleFieldEntity>();
			entity.SetAliveFsmInitActive();
			callback?.Invoke(entity);
		});
	}
}
