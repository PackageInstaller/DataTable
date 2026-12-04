#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Client;

public class NewGuideStandalone_Client : TPSGame_Client
{
	protected override string GameModeTag => "Standalone";

	public void UnLoadLevelControllerSet(uint idMS, uint extendID, uint levelIndex, bool isLaunchOnLoad = true)
	{
		OnUnLoadAllLevelControllerSet(idMS, extendID, levelIndex, isLaunchOnLoad);
	}

	private void SimulateCreateRole(List<TestRoleData> testRoleDatas)
	{
		NetworkedPlayerLifecycleBaseComponent singletonComponent = world.GetSingletonComponent<NetworkedPlayerLifecycleBaseComponent>();
		BattlePlayerSyncInfo battlePlayerSyncInfo = new BattlePlayerSyncInfo
		{
			PlayerId = DSConnectionBlackBoard.PlayerId,
			GroupId = 0u,
			GroupIndex = 0u
		};
		if (testRoleDatas != null)
		{
			for (int i = 0; i < testRoleDatas.Count; i++)
			{
				TestRoleData testRoleData = testRoleDatas.get_Item(i);
				if (testRoleData != null)
				{
					RoleInfo roleInfo = new RoleInfo
					{
						RoleId = testRoleData.RoleID,
						RoleSkinID = testRoleData.RoleSkin.skinId,
						Level = 0
					};
					PWeaponSkin item = new PWeaponSkin
					{
						id = testRoleData.WeaponSkin.skinId,
						SkinVariantID = testRoleData.WeaponSkin.skinVariantId
					};
					roleInfo.WeaponSkin.Add(item);
					roleInfo.WeaponSkinVariantIdList.AddRange(testRoleData.WeaponSkin.matList);
					PWeaponSkin item2 = new PWeaponSkin
					{
						id = testRoleData.MeleeWeaponSkin.skinId,
						SkinVariantID = testRoleData.MeleeWeaponSkin.skinVariantId
					};
					roleInfo.MeleeWeaponSkin.Add(item2);
					roleInfo.MeleeWeaponSkinVariantIdList.AddRange(testRoleData.MeleeWeaponSkin.matList);
					battlePlayerSyncInfo.RoleInfos.Add(roleInfo);
				}
			}
		}
		singletonComponent.SpawningStandalonePlayers.Enqueue((PlayerSyncInfo)battlePlayerSyncInfo);
	}

	private void SimulateCreateMonster(List<TestMonsterData> testMonsterDatas)
	{
		if (testMonsterDatas == null)
		{
			return;
		}
		for (int i = 0; i < testMonsterDatas.Count; i++)
		{
			TestMonsterData testMonsterData = testMonsterDatas.get_Item(i);
			if (testMonsterData != null)
			{
				EntitySpawnUtil.SpawnMonsterEntity(world, new MonsterSpawnInfo
				{
					MonsterInstanceId = testMonsterData.MonsterID,
					SpawnPos = testMonsterData.MonsterSpawnPos,
					SpawnRot = testMonsterData.MonsterSpawnsRot
				});
			}
		}
	}

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		CGameFaceStandLone_Client cGameFaceStandLone_Client = new CGameFaceStandLone_Client(world, GameFaceType.GameFaceTutorial_Client, faceParams)
		{
			mBaseGame = this
		};
		mGameFace = cGameFaceStandLone_Client;
		if (mGameFace == null)
		{
			Log.Error("[ERROR]:Standalone Mode Launch Error,gameface NULL");
		}
		SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get((int)DSConnectionBlackBoard.GameMapId);
		EntitySpawnUtil.SpawnConfigPlayerRole(world, DSConnectionBlackBoard.PlayerId, "", sceneGameModeConfig.RoleConfig);
	}
}
