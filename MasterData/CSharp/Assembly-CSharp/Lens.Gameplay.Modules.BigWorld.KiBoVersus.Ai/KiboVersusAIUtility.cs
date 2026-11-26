using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;

public class KiboVersusAIUtility
{
	public static Dictionary<int, int> m_petId2EntityIdDict = new Dictionary<int, int>();

	public static float lastSummonLerp = 0f;

	public static List<EntityHandle> kibos;

	public static ulong robotSourcePetGuid = 9000000uL;

	public static void Clear()
	{
		m_petId2EntityIdDict.Clear();
		lastSummonLerp = 0f;
	}

	public static ulong GenerateRobotSourcePetGuid()
	{
		return robotSourcePetGuid++;
	}

	public static int CreateRobotKiBoEntity(Vector3 position, int petId, Quaternion qua, ECampType campType, int level, Action<EntityHandle> kiBoShowEnd, int cardIndex, bool useSimulatorData)
	{
		EntityManager.CreateRobotKiBoData kiBoData = new EntityManager.CreateRobotKiBoData
		{
			position = position,
			petID = petId,
			rotation = qua,
			campType = campType,
			level = level,
			useSimulatorData = useSimulatorData,
			kiboSimulatorSolt = cardIndex
		};
		if (useSimulatorData)
		{
			KiboDuelSimulatorEntityData kiboDuelSimulatorEntityData = null;
			kiboDuelSimulatorEntityData = ((campType != ECampType.Red) ? ((KiboDuelSimulatorEntityData)KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData) : ((KiboDuelSimulatorEntityData)KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData));
			kiBoData.source_pet_guid = kiboDuelSimulatorEntityData.kiboTeamList.get_Item(cardIndex).source_pet_guid;
		}
		else
		{
			kiBoData.source_pet_guid = GenerateRobotSourcePetGuid();
		}
		int num = KiboDuelAPI.GetMapData().GetSummonType().get_Item(1);
		if (num == 0 && m_petId2EntityIdDict.TryGetValue(kiBoData.petID, out var value))
		{
			EntityManager.RemoveEntityWithEntityId(value);
			m_petId2EntityIdDict.Remove(kiBoData.petID);
		}
		int num2 = EntityManager.CreateRobotKiBoEntity(kiBoData, (EntityHandle kiBoEntity) =>
		{
			kiBoEntity.GetEntity<AliveEntity>().ai.StopGraph();
			KiBoEnemySummonData kiBoEnemySummonData = ClassManager.Get<KiBoEnemySummonData>();
			kiBoEnemySummonData.kiBoEntity = kiBoEntity;
			kiBoEnemySummonData.petCfgId = kiBoData.petID;
			kiBoEnemySummonData.onKiBoShowEnd = kiBoShowEnd;
			BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>()?.data.redPlayer.entity.Transmit(ETransmitType.KiBoSummonShow, kiBoEnemySummonData);
			KiboDuelAPI.ShowEnemyNpcSummonAnim();
			ClassManager.Free(kiBoEnemySummonData);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.RobotKiBoSummon);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoSummon, VarList.Get() < (int)KiboDuelDefine.EnemyCamp < kiBoData.petID);
			CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
			e.int1Arg = kiBoEntity.entity.data.entityId;
			e.int2Arg = kiBoData.petID;
			ExternalManager.DispatchEvent(EExternalEventType.RobotKiBoSummon, e);
			ClassManager.Free(e);
			KiBoService.AddSummonData(kiBoEntity.GetEntity<KiBoEntity>().data);
		});
		if (num == 0 && !m_petId2EntityIdDict.ContainsKey(kiBoData.petID))
		{
			m_petId2EntityIdDict.Add(kiBoData.petID, num2);
		}
		return num2;
	}

	public static int GetNearstKiboEntity(EntityHandle selfKibo, ETargetType targetType)
	{
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(selfKibo.entity.data.campType, targetType);
		if (kibos == null)
		{
			kibos = new List<EntityHandle>();
		}
		else
		{
			kibos.Clear();
		}
		EntityManager.GetKiBoList(targetCampType, kibos);
		float num = float.PositiveInfinity;
		EntityHandle entityHandle = null;
		foreach (EntityHandle kibo in kibos)
		{
			KiBoEntity kiBoEntity = kibo?.GetEntity<KiBoEntity>();
			if (kiBoEntity != null && kiBoEntity.IsValid() && kiBoEntity.data.aliveState == EEntityAliveState.Alive && kibo != selfKibo)
			{
				float num2 = Vector3.Distance(kiBoEntity.data.transform.position, selfKibo.entity.data.transform.position);
				if (num2 < num)
				{
					num = num2;
					entityHandle = kibo;
				}
			}
		}
		return entityHandle?.entity.data.entityId ?? (-1);
	}

	public static bool IsKiboPvpPreloadBt()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return true;
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVP || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			return !Macro.KIBO_VERSUS_AI_RUN_SERVICE;
		}
		return true;
	}

	public static bool IsKiboPvpRunBt()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return true;
		}
		if ((KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVP || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP) && Macro.KIBO_VERSUS_AI_RUN_SERVICE)
		{
			return false;
		}
		return true;
	}

	public static void IsPausePlayerAi(bool pause)
	{
		if (pause)
		{
			EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>()?.ai.StopGraph();
			EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>()?.ai.StopBehaviour();
		}
		else
		{
			EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>()?.ai.StartGraph();
			EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>()?.ai.StartBehaviour();
		}
	}
}
