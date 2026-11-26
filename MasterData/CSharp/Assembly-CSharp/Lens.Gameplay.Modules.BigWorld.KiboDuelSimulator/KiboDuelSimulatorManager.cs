using System;
using System.Collections.Generic;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;

public class KiboDuelSimulatorManager
{
	public readonly List<int> m_petCommonSkill;

	public bool inSimulatorBattle;

	private static KiboDuelSimulatorManager m_instance;

	private Dictionary<ECampType, Dictionary<ulong, EntityHandle>> m_cardToKBo = new Dictionary<ECampType, Dictionary<ulong, EntityHandle>>();

	private int precount;

	public KiboDuelSimulatorData kiboDuelTeam { get; } = new KiboDuelSimulatorData();

	public static KiboDuelSimulatorManager instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new KiboDuelSimulatorManager();
			}
			return m_instance;
		}
	}

	public KiBoRingSimulatorCardGroup redKiBoRingSimulatorCardGroup { get; private set; }

	public KiBoRingPlayerCardGroup blueKiBoRingPlayerCardGroup { get; private set; }

	public bool isRing => instance.kiboDuelTeam.isRing;

	public void OnCreateCardRingKiBo(ECampType campType, ulong cardUid, EntityHandle entityHandle)
	{
		if (!m_cardToKBo.ContainsKey(campType))
		{
			m_cardToKBo.Add(campType, new Dictionary<ulong, EntityHandle>());
		}
		m_cardToKBo.get_Item(campType).Add(cardUid, entityHandle);
	}

	public EntityHandle GetCardKiBo(ECampType campType, ulong cardUid)
	{
		if (m_cardToKBo.TryGetValue(campType, out var value) && value.TryGetValue(cardUid, out var value2))
		{
			return value2;
		}
		return null;
	}

	public EntityHandle GetEntityByUid(ulong cardUid)
	{
		if (m_cardToKBo.TryGetValue(ECampType.Blue, out var value) && value.TryGetValue(cardUid, out var value2))
		{
			return value2;
		}
		return null;
	}

	public void OnRemoveCardRingKiBo(ECampType campType, ulong cardUid)
	{
		m_cardToKBo.get_Item(campType).Remove(cardUid);
	}

	private KiboDuelSimulatorManager()
	{
	}

	private void PreBattle()
	{
		KiboDuelAPI.kiboDuelType = ClientKiboDuelType.KiboRing_PVE;
		StoreKibo();
		redKiBoRingSimulatorCardGroup = new KiBoRingSimulatorCardGroup(ECampType.Red);
		redKiBoRingSimulatorCardGroup.InitKiBoCardList(kiboDuelTeam.enemyData.kiboTeamList);
	}

	private void StoreKibo()
	{
		for (int i = 0; i < 8; i++)
		{
			KiboSimulatorKiboData kiboSimulatorKiboData = kiboDuelTeam.heroData.kiboTeamList.get_Item(i);
			if (kiboSimulatorKiboData.kiboId <= 0)
			{
				continue;
			}
			PetbaseInfo petbaseInfo = new PetbaseInfo();
			ulong source_pet_guid = kiboSimulatorKiboData.source_pet_guid;
			Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(source_pet_guid, isCreate: true);
			petbaseInfo.guid = source_pet_guid;
			petbaseInfo.lv = (uint)kiboSimulatorKiboData.level;
			petbaseInfo.configId = (uint)kiboSimulatorKiboData.kiboId;
			pet.Populate(petbaseInfo);
			List<List<SkillBaseData>> skillInfo = kiboDuelTeam.heroData.GetSkillInfo(i);
			Dictionary<int, AttrInfo> simulatorAttribute = DataPropertyUtility.GetSimulatorAttribute(kiboSimulatorKiboData.kiboId, kiboSimulatorKiboData.level, skillInfo.get_Item(1), skillInfo.get_Item(0));
			pet.Populate(petbaseInfo);
			Lens.Gameplay.UI.PetData pet2 = StoreManager.GetStore<KiBoDuelStore>().GetPet(source_pet_guid, isCreate: true);
			pet2.lv = pet.lv;
			pet2.rank = pet.rank;
			pet2.speed = pet.speed;
			pet2.grade = pet.grade;
			pet2.cardIndex = (uint)i;
			pet2.configId = pet.configId;
			pet2.attrDict.Clear();
			foreach (KeyValuePair<int, AttrInfo> item in simulatorAttribute)
			{
				pet.attrDict.set_Item(item.Key, item.Value);
				pet2.attrDict.set_Item(item.Key, item.Value);
			}
		}
	}

	public void StartSimulatorBattle()
	{
		PreBattle();
		inSimulatorBattle = true;
		Macro.IsKiboDuelSimulator = true;
		Macro.IsBattleSimulator = true;
		EntityManager.entityDyingHandler.Remove(OnKiboDyingRestoreCost);
		EntityManager.entityDyingHandler.Add(OnKiboDyingRestoreCost);
		MJLog.LogError("开始模拟器战斗");
		if (kiboDuelTeam.isRing)
		{
			MJLog.LogError("启动模拟器战斗");
			Macro.IsKiboRingSimulator = true;
			RingPreCreateKiBoEntity(() =>
			{
				MJLog.LogError("启动模拟器战斗完成");
				if (blueKiBoRingPlayerCardGroup == null)
				{
					blueKiBoRingPlayerCardGroup = new KiBoRingPlayerCardGroup(ECampType.Blue);
				}
				blueKiBoRingPlayerCardGroup.InitKiBoCardList();
				AzurWorld.kiboRingSimulatorSceneMgr.SetCurrentLevel(kiboDuelTeam.tdInfoId);
				LuaShitManager.L_PetDuelStore.DoAction("setCurChallengeLevelId", kiboDuelTeam.tdInfoId);
				StoreManager.GetStore<KiBoDuelStore>().curChallengeLevelId = kiboDuelTeam.tdInfoId;
				AzurWorld.proxyCenter.ToSimulate(kiboDuelTeam.GetMapTd().art, ESimulateType.KiboDuelSimulate);
			});
		}
		else
		{
			KiboDuelAPI.SetCurrentLevel(kiboDuelTeam.tdInfoId);
			LuaShitManager.L_PetDuelStore.DoAction("setCurChallengeLevelId", kiboDuelTeam.tdInfoId);
			StoreManager.GetStore<KiBoDuelStore>().curChallengeLevelId = kiboDuelTeam.tdInfoId;
			AzurWorld.proxyCenter.ToSimulate(kiboDuelTeam.GetMapTd().art, ESimulateType.KiboDuelSimulate);
		}
	}

	private void RingPreCreateKiBoEntity(Action callback)
	{
		precount = 0;
		int createEndCount = 0;
		for (int i = 0; i < 8; i++)
		{
			if (kiboDuelTeam.heroData.kiboTeamList.get_Item(i).kiboId > 0)
			{
				precount++;
			}
		}
		foreach (KiboSimulatorKiboData kiboTeam in kiboDuelTeam.enemyData.kiboTeamList)
		{
			if (kiboTeam.kiboId > 0)
			{
				precount++;
			}
		}
		for (int j = 0; j < kiboDuelTeam.heroData.kiboTeamList.Count; j++)
		{
			KiboSimulatorKiboData kiboSimulatorKiboData = kiboDuelTeam.heroData.kiboTeamList.get_Item(j);
			if (kiboSimulatorKiboData.kiboId <= 0)
			{
				continue;
			}
			int kiboId = kiboSimulatorKiboData.kiboId;
			int level = kiboSimulatorKiboData.level;
			EntityManager.CreateRobotKiBoData kiBoData = new EntityManager.CreateRobotKiBoData
			{
				position = Vector3.zero,
				petID = kiboId,
				rotation = Quaternion.identity,
				campType = ECampType.Blue,
				level = level,
				useSimulatorData = true,
				kiboSimulatorSolt = j,
				source_pet_guid = kiboSimulatorKiboData.source_pet_guid,
				state = KiBoCardProperty.State.Card
			};
			EntityManager.CreateRobotKiBoEntity(kiBoData, (EntityHandle kibo) =>
			{
				AliveEntity entity = kibo.GetEntity<AliveEntity>();
				entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch);
				entity.SetLogicActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Debug);
				OnCreateCardRingKiBo(ECampType.Blue, kiBoData.source_pet_guid, kibo);
				int num2 = createEndCount;
				createEndCount = num2 + 1;
				if (createEndCount >= precount)
				{
					MJLog.LogError("预生成完毕");
					callback?.Invoke();
				}
			});
		}
		for (int num = 0; num < kiboDuelTeam.enemyData.kiboTeamList.Count; num++)
		{
			KiboSimulatorKiboData kiboSimulatorKiboData2 = kiboDuelTeam.enemyData.kiboTeamList.get_Item(num);
			int kiboId2 = kiboSimulatorKiboData2.kiboId;
			int level2 = kiboSimulatorKiboData2.level;
			if (kiboSimulatorKiboData2.kiboId <= 0)
			{
				continue;
			}
			EntityManager.CreateRobotKiBoData kiBoData2 = new EntityManager.CreateRobotKiBoData
			{
				position = Vector3.zero,
				petID = kiboId2,
				rotation = Quaternion.identity,
				campType = ECampType.Red,
				level = level2,
				useSimulatorData = true,
				kiboSimulatorSolt = num,
				source_pet_guid = kiboSimulatorKiboData2.source_pet_guid,
				state = KiBoCardProperty.State.Card
			};
			EntityManager.CreateRobotKiBoEntity(kiBoData2, (EntityHandle kibo) =>
			{
				AliveEntity entity = kibo.GetEntity<AliveEntity>();
				entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch);
				entity.SetLogicActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Debug);
				OnCreateCardRingKiBo(ECampType.Red, kiBoData2.source_pet_guid, kibo);
				int num2 = createEndCount;
				createEndCount = num2 + 1;
				if (createEndCount >= precount)
				{
					MJLog.LogError("预生成完毕");
					callback?.Invoke();
				}
			});
		}
	}

	public void ResetDebugAllKiboEntityLogic()
	{
		List<EntityHandle> kiBoEntityList = EntityManager.GetKiBoEntityList();
		for (int i = 0; i < kiBoEntityList.Count; i++)
		{
			AliveEntity entity = kiBoEntityList.get_Item(i).GetEntity<AliveEntity>();
			entity?.SetLogicActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Debug);
			if (entity?.ai == null)
			{
				Debug.LogError("kiboEntity.transform.name " + entity.transform.name + " 无AI");
			}
			entity?.ai.StopGraph();
		}
	}

	public void setPosAndRot()
	{
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		Quaternion quaternion = Quaternion.LookRotation(KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red) - endPos);
		CameraManager.GetTactics().SetCameraPOVHV(quaternion.eulerAngles.y, quaternion.eulerAngles.x);
	}

	public void ExitBattle()
	{
		inSimulatorBattle = false;
		m_cardToKBo.Clear();
		EntityManager.entityDyingHandler.Remove(OnKiboDyingRestoreCost);
		KiboDuelAPI.EndBattle();
		AzurWorld.proxyCenter.ToSimulate(99997, ESimulateType.KiboDuelSimulate);
		redKiBoRingSimulatorCardGroup.Clear();
		redKiBoRingSimulatorCardGroup = null;
		blueKiBoRingPlayerCardGroup?.Clear();
	}

	private void OnKiboDyingRestoreCost(EntityHandle obj)
	{
		if (!Macro.IsKiboDuelSimulator)
		{
			return;
		}
		KiBoEntity entity = obj.GetEntity<KiBoEntity>();
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		KiboDuelSceneData mapData = KiboDuelAPI.GetMapData();
		if (mapData != null && !(null == mapData.m_TdKiboDuel) && BattleManager.kiBoFieldEntity != null && BattleManager.kiBoFieldEntity.IsValid())
		{
			KiBoFieldData data = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data;
			EntityHandle entityHandle = null;
			float num = 0f;
			if (entity.data.campType == KiboDuelDefine.SelfCamp)
			{
				num = mapData.m_TdKiboDuel.playerCost;
				entityHandle = data.bluePlayer;
			}
			else if (entity.data.campType == KiboDuelDefine.EnemyCamp)
			{
				num = mapData.m_TdKiboDuel.npcCost;
				entityHandle = data.redPlayer;
			}
			if (!(num <= 0f) && entityHandle != null && entityHandle.IsValid())
			{
				entityHandle.GetEntity<PlayerEntity>().data.aliveProperty.ChangeCost(num);
			}
		}
	}
}
