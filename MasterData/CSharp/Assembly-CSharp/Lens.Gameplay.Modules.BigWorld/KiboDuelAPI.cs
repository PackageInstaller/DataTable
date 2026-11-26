using System.Collections.Generic;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboDuelAPI
{
	public static ClientKiboDuelType kiboDuelType = ClientKiboDuelType.None;

	public static List<KiBoDuelLuaWrapper.KiBoEntityData> kiBoEntityDataList = new List<KiBoDuelLuaWrapper.KiBoEntityData>();

	public static List<EntityHandle> tmpKiBoEntityList = new List<EntityHandle>();

	private static IKiboDuelMgr m_CurKiboDuelMgr;

	private static KiBoDuelSceneManager m_KiboDuelMgr => AzurWorld.KiBoDuelSceneMgr;

	private static NestCoopKiboDuelMgr m_NestCoopKiboDuelMgr => AzurWorld.NestCoopKiboDuelMgr;

	private static KiboRingSimulatorSceneManager m_KiboRingSimulatorMgr => AzurWorld.kiboRingSimulatorSceneMgr;

	private static KiboDuelArenaManager m_KiboDuelArenaMgr => AzurWorld.KiboDuelArenaMgr;

	private static IKiboBattleScene m_KiboBattleSceneManager
	{
		get
		{
			if (!Macro.IsKiboRingSimulator)
			{
				return AzurWorld.KiBoDuelSceneMgr;
			}
			return AzurWorld.kiboRingSimulatorSceneMgr;
		}
	}

	public static void SetKiboDuelMgr(IKiboDuelMgr mgr)
	{
		m_CurKiboDuelMgr = mgr;
	}

	public static bool IsKiboDuelMgrValid()
	{
		return m_CurKiboDuelMgr != null;
	}

	public static bool IsInKiBoDuel()
	{
		if (m_CurKiboDuelMgr == null)
		{
			return false;
		}
		return m_CurKiboDuelMgr.IsInKiBoDuel();
	}

	public static void EnterKiboArenaAudioState(EKiboArenaAudioState state, object token)
	{
		if (m_CurKiboDuelMgr is KiboDuelArenaManager kiboDuelArenaManager && kiboDuelArenaManager.IsInKiBoDuel())
		{
			kiboDuelArenaManager.EnterAudioState(state, token);
		}
	}

	public static void ExitKiboArenaAudioState(EKiboArenaAudioState state, object token)
	{
		if (m_CurKiboDuelMgr is KiboDuelArenaManager kiboDuelArenaManager && kiboDuelArenaManager.IsInKiBoDuel())
		{
			kiboDuelArenaManager.ExitAudioState(state, token);
		}
	}

	public static List<int> GetKiboArenaSelfInFightEntityIds()
	{
		if (!(m_CurKiboDuelMgr is KiboDuelArenaManager kiboDuelArenaManager) || !kiboDuelArenaManager.IsInKiBoDuel())
		{
			return null;
		}
		return kiboDuelArenaManager.GetSelfListEnitityId();
	}

	public static bool IsInNestCoop()
	{
		if (m_NestCoopKiboDuelMgr == null)
		{
			return false;
		}
		return m_NestCoopKiboDuelMgr.IsInKiBoDuel();
	}

	public static bool IsInKiBoArena()
	{
		if (!m_KiboRingSimulatorMgr.IsInKiBoDuel())
		{
			return m_KiboDuelArenaMgr.IsInKiBoDuel();
		}
		return true;
	}

	public static KiboDuelSceneData GetMapData()
	{
		if (m_CurKiboDuelMgr == null)
		{
			return null;
		}
		return m_CurKiboDuelMgr.GetMapData();
	}

	public static bool IsSummonPosValid()
	{
		if (m_CurKiboDuelMgr == null || !m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			return false;
		}
		return m_CurKiboDuelMgr.IsPosValid();
	}

	public static void SetCurrentLevelBuff(List<int> buffList)
	{
		if (m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			m_CurKiboDuelMgr.SetCurrentLevelBuff(buffList);
		}
	}

	public static void KiBoDragSummonStart(ulong guid, int pointerId = 0)
	{
		KiBoSummonStart(guid, isDragging: true, pointerId);
	}

	public static void KiBoSummonStart(ulong guid, bool isDragging = false, int pointerId = 0)
	{
		if (EntityManager.MainPlayer != null && m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			ETransmitType transmitType = m_CurKiboDuelMgr.GetTransmitType(EKiboDuelOpType.SummonStart);
			if (transmitType == ETransmitType.None)
			{
				MJLog.LogError("[KIBO_DUEL][SummonMsg]SummonStart is none", ELogModule.KiboDuel);
				return;
			}
			KiBoSummonData kiBoSummonData = ClassManager.Get<KiBoSummonData>();
			kiBoSummonData.kiBoGuid = guid;
			kiBoSummonData.isDragging = isDragging;
			kiBoSummonData.pointerId = pointerId;
			EntityManager.MainPlayer.entity.Transmit(transmitType, kiBoSummonData);
			ClassManager.Free(kiBoSummonData);
		}
	}

	public static void KiBoFreeSummonStart(ulong guid, Vector3 pos, float rot)
	{
		if (EntityManager.MainPlayer != null && m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			ETransmitType transmitType = m_CurKiboDuelMgr.GetTransmitType(EKiboDuelOpType.SummonStart);
			if (transmitType == ETransmitType.None)
			{
				MJLog.LogError("[KIBO_DUEL][SummonMsg]SummonStart is none", ELogModule.KiboDuel);
				return;
			}
			KiBoSummonData kiBoSummonData = ClassManager.Get<KiBoSummonData>();
			kiBoSummonData.kiBoGuid = guid;
			kiBoSummonData.lockPos = true;
			kiBoSummonData.pos = pos;
			kiBoSummonData.rot = rot;
			EntityManager.MainPlayer.entity.Transmit(transmitType, kiBoSummonData);
			ClassManager.Free(kiBoSummonData);
		}
	}

	public static void KiBoSummonCancel()
	{
		if (EntityManager.MainPlayer != null && m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			ETransmitType transmitType = m_CurKiboDuelMgr.GetTransmitType(EKiboDuelOpType.SummonCancel);
			if (transmitType == ETransmitType.None)
			{
				MJLog.LogError("[KIBO_DUEL][SummonMsg]SummonCancel is none", ELogModule.KiboDuel);
			}
			else
			{
				EntityManager.MainPlayer.entity.Transmit(transmitType, null);
			}
		}
	}

	public static void KiBoSummonConfirm()
	{
		if (EntityManager.MainPlayer != null && m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			ETransmitType transmitType = m_CurKiboDuelMgr.GetTransmitType(EKiboDuelOpType.SummonConfirm);
			if (transmitType == ETransmitType.None)
			{
				MJLog.LogError("[KIBO_DUEL][SummonMsg]SummonConfirm is none", ELogModule.KiboDuel);
			}
			else
			{
				EntityManager.MainPlayer.entity.Transmit(transmitType, null);
			}
		}
	}

	public static void KiBoSummonChangePos(Vector3 pos)
	{
		if (EntityManager.MainPlayer != null && m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			ETransmitType transmitType = m_CurKiboDuelMgr.GetTransmitType(EKiboDuelOpType.SummonChangePos);
			if (transmitType == ETransmitType.None)
			{
				MJLog.LogError("[KIBO_DUEL][SummonMsg]SummonChangePos is none", ELogModule.KiboDuel);
				return;
			}
			KiBoSummonChangePosData kiBoSummonChangePosData = ClassManager.Get<KiBoSummonChangePosData>();
			kiBoSummonChangePosData.pos = pos;
			EntityManager.MainPlayer.entity.Transmit(transmitType, kiBoSummonChangePosData);
			ClassManager.Free(kiBoSummonChangePosData);
		}
	}

	public static void KiBoSummonReplace(ulong guid)
	{
		if (EntityManager.MainPlayer != null && m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			ETransmitType transmitType = m_CurKiboDuelMgr.GetTransmitType(EKiboDuelOpType.SummonReplace);
			if (transmitType == ETransmitType.None)
			{
				MJLog.LogError("[KIBO_DUEL][SummonMsg]SummonReplace is none", ELogModule.KiboDuel);
				return;
			}
			KiBoSummonData kiBoSummonData = ClassManager.Get<KiBoSummonData>();
			kiBoSummonData.kiBoGuid = guid;
			EntityManager.MainPlayer.entity.Transmit(transmitType, kiBoSummonData);
			ClassManager.Free(kiBoSummonData);
		}
	}

	public static void KiBoSummonClear()
	{
		if (EntityManager.MainPlayer != null && m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			ETransmitType transmitType = m_CurKiboDuelMgr.GetTransmitType(EKiboDuelOpType.SummonClear);
			if (transmitType == ETransmitType.None)
			{
				MJLog.LogError("[KIBO_DUEL][SummonMsg]SummonClear is none", ELogModule.KiboDuel);
			}
			else
			{
				EntityManager.MainPlayer.entity.Transmit(transmitType, null);
			}
		}
	}

	public static bool IsInSelfSummonArea(Vector3 pos, float colliderParm, bool isGlobal)
	{
		if (m_CurKiboDuelMgr == null || !m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			return false;
		}
		return m_CurKiboDuelMgr.IsInSelfSummonArea(pos, colliderParm, isGlobal);
	}

	public static KiBoDuelData GetDuelData()
	{
		return KiboDuelHelper.GetDuelData();
	}

	public static void RestartDuel()
	{
		if (m_KiboRingSimulatorMgr.IsInKiBoDuel())
		{
			m_KiboRingSimulatorMgr.RestartDuel();
		}
		else
		{
			m_CurKiboDuelMgr.RestartDuel();
		}
	}

	public static bool IsInSummonArea(ECampType campType, Vector3 pos)
	{
		if (m_CurKiboDuelMgr == null || !m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			return false;
		}
		return m_CurKiboDuelMgr.IsInSummonArea(campType, pos);
	}

	public static List<KiBoDuelLuaWrapper.KiBoEntityData> GetAllEntityData()
	{
		kiBoEntityDataList.Clear();
		EntityManager.GetKiBoList(tmpKiBoEntityList);
		foreach (EntityHandle tmpKiBoEntity in tmpKiBoEntityList)
		{
			Entity entity = tmpKiBoEntity.entity;
			KiBoDuelLuaWrapper.KiBoEntityData item = new KiBoDuelLuaWrapper.KiBoEntityData
			{
				entityTrans = entity.transform.GetRawTransform(),
				campType = entity.data.campType,
				entityType = entity.data.entityType
			};
			kiBoEntityDataList.Add(item);
		}
		return kiBoEntityDataList;
	}

	public static void EnterKiBoVersusCommonSkill(int slotId)
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.IsValid())
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity.entity != null)
			{
				SkillProperty.Skill skillBySlot = (controllingEntity.entity as AliveEntity).data.skillProperty.GetSkillBySlot(slotId);
				GenericIntTransmitArgs genericIntTransmitArgs = new GenericIntTransmitArgs
				{
					value = skillBySlot.id
				};
				mainPlayer.entity.Transmit(ETransmitType.KiBoPlayerSkillEnter, genericIntTransmitArgs);
			}
		}
	}

	public static void OutKiBoVersusCommonSkill()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.IsValid())
		{
			mainPlayer.entity.Transmit(ETransmitType.KiBoPlayerSkillOut, null);
		}
	}

	public static void DoKiBoVersusCommonSkill1()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			return;
		}
		using UIControlSkillTransmitArgs uIControlSkillTransmitArgs = ClassManager.Get<UIControlSkillTransmitArgs>();
		uIControlSkillTransmitArgs.inputEventType = EInputEventType.KiBoVersusCommonSkill1;
		mainPlayer.entity.Transmit(ETransmitType.UIControlSkill, uIControlSkillTransmitArgs);
	}

	public static void DoKiBoVersusCommonSkill2()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			return;
		}
		using UIControlSkillTransmitArgs uIControlSkillTransmitArgs = ClassManager.Get<UIControlSkillTransmitArgs>();
		uIControlSkillTransmitArgs.inputEventType = EInputEventType.KiBoVersusCommonSkill2;
		mainPlayer.entity.Transmit(ETransmitType.UIControlSkill, uIControlSkillTransmitArgs);
	}

	public static void EndKiboDuel(bool flag)
	{
		if (m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			m_CurKiboDuelMgr.EndKiboDuel(flag);
		}
	}

	public static void SwitchBirdView()
	{
		if (m_NestCoopKiboDuelMgr.IsInKiboDuel())
		{
			m_NestCoopKiboDuelMgr.SwitchBirdView();
		}
		else if (m_KiboDuelArenaMgr.IsInKiBoDuel())
		{
			m_KiboDuelArenaMgr.SwitchBirdView();
		}
		else
		{
			m_KiboBattleSceneManager.SwitchBirdView();
		}
	}

	public static void ResumeKiboDuel(bool flag)
	{
		if (m_NestCoopKiboDuelMgr.IsInKiboDuel())
		{
			m_NestCoopKiboDuelMgr.ResumeKiboDuel(flag);
		}
		else if (m_KiboDuelArenaMgr.IsInKiBoDuel())
		{
			m_KiboDuelArenaMgr.ResumeKiboDuel(flag);
		}
		else
		{
			m_KiboBattleSceneManager.ResumeKiboDuel(flag);
		}
	}

	public static bool IsEnableBirdView()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return true;
		}
		return m_KiboDuelMgr.enableBirdView;
	}

	public static bool IsBattleExit()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return m_KiboRingSimulatorMgr.IsBattleExit;
		}
		return m_KiboDuelMgr.IsBattleExit;
	}

	public static bool GetSimpleTerrainHeight(Vector3 pos, out float height)
	{
		height = 0f;
		if (m_CurKiboDuelMgr == null || !m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			return false;
		}
		return m_CurKiboDuelMgr.GetSimpleTerrainHeight(pos, out height);
	}

	public static bool HasSimpleTerrain()
	{
		if (m_CurKiboDuelMgr == null || !m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			return false;
		}
		return m_CurKiboDuelMgr.HasSimpleTerrain();
	}

	public static int GetMaxCost()
	{
		if (AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			int num = AzurWorld.KiboDuelArenaMgr.GetMapData()?.GetMaxCost() ?? 3;
			if (num == 0)
			{
				num = 3;
			}
			return num;
		}
		if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(AzurWorld.KiboDuelSystemMgr.GetNestLevelId()).cost.TryGetValue(305, out var value);
			if (value == 0)
			{
				return 8;
			}
			return value;
		}
		int num2 = LuaShitManager.L_PetDuelStore.DoFunc<int>("getCurChallengeLevelId");
		num2 = ((num2 != 0) ? num2 : 1001);
		TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(num2).GetCost().TryGetValue(305, out var value2);
		if (value2 == 0f)
		{
			value2 = 8f;
		}
		return (int)value2;
	}

	public static int GetMaxSummonCount()
	{
		if (m_CurKiboDuelMgr != null && m_CurKiboDuelMgr.IsInKiBoDuel())
		{
			KiboDuelSceneData mapData = m_CurKiboDuelMgr.GetMapData();
			if (mapData != null)
			{
				return mapData.GetMaxSummonCount();
			}
		}
		return TDGameTable.QueryInt(ConstType.KIBO_SUMMON_MAX_COUNT, 3);
	}

	public static KiBoRingPlayerCardGroup GetPlayerCardGroup()
	{
		if (m_CurKiboDuelMgr is KiboRingSimulatorSceneManager kiboRingSimulatorSceneManager)
		{
			return kiboRingSimulatorSceneManager.blueKiBoRingPlayerCardGroup;
		}
		if (m_CurKiboDuelMgr is KiboDuelArenaManager kiboDuelArenaManager)
		{
			return kiboDuelArenaManager.blueKiBoRingPlayerCardGroup;
		}
		MJLog.LogError("[KIBO_COST_TRACE][GetPlayerCardGroup] mgr type not matched, return null. kiboDuelType={0}, mgr={1}", kiboDuelType, (m_CurKiboDuelMgr == null) ? "null" : m_CurKiboDuelMgr.GetType().Name, ELogModule.KiboArena);
		return null;
	}

	public static void SwitchEnterKiboDuel()
	{
		m_KiboBattleSceneManager.SwitchEnterKiboDuel();
	}

	public static void DisposePlayerUnitAdapter()
	{
		m_KiboBattleSceneManager.DisposePlayerUnitAdapter();
	}

	public static void SetSkillEnable(bool enable)
	{
		m_KiboBattleSceneManager.SetSkillEnable(enable);
	}

	public static void SetSummonEnable(bool enable)
	{
		if (kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			m_KiboDuelArenaMgr.SetSummonEnable(enable);
		}
		else
		{
			m_KiboBattleSceneManager.SetSummonEnable(enable);
		}
	}

	public static void StartBattle()
	{
		m_KiboBattleSceneManager.StartBattle();
	}

	public static bool IsPrepareToKiboDuel()
	{
		return m_KiboBattleSceneManager.IsPrepareToKiboDuel();
	}

	public static int GetCurrentLevel()
	{
		return m_KiboBattleSceneManager.GetCurrentLevel();
	}

	public static void SetUseKiBoDuelData(bool isUseKiBoDuelData)
	{
		m_KiboBattleSceneManager.SetUseKiBoDuelData(isUseKiBoDuelData);
	}

	public static void SetCurrentLevel(int level)
	{
		m_KiboBattleSceneManager.SetCurrentLevel(level);
	}

	public static Vector3 GetPos(int groupId, int index)
	{
		return m_KiboBattleSceneManager.GetPos(groupId, index);
	}

	public static void SetPerformanceObj(GameObject obj)
	{
		m_KiboBattleSceneManager.SetPerformanceObj(obj);
	}

	public static bool CanSummon()
	{
		if (kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			return m_KiboDuelArenaMgr.canSummon;
		}
		return m_KiboBattleSceneManager.CanSummon();
	}

	public static bool CanSkill()
	{
		return m_KiboBattleSceneManager.CanSkill();
	}

	public static List<int> GetCurrentLevelBuff()
	{
		return m_KiboBattleSceneManager.GetCurrentLevelBuff();
	}

	public static void ShowEnemyNpcSummonAnim()
	{
		m_KiboBattleSceneManager.ShowEnemyNpcSummonAnim();
	}

	public static void GetSummonAreaLinePosList(ECampType campType, List<Vector3> linePosList)
	{
		if (kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			m_KiboDuelArenaMgr.GetSummonAreaLinePosList(campType, linePosList);
		}
		else
		{
			m_KiboBattleSceneManager.GetSummonAreaLinePosList(campType, linePosList);
		}
	}

	public static void EndBattle()
	{
		m_KiboBattleSceneManager.EndBattle();
	}

	public static bool IsUseKiboDuelData()
	{
		if (!m_KiboBattleSceneManager.IsUseKiBoDuelData())
		{
			return m_NestCoopKiboDuelMgr.IsUseKiBoDuelData();
		}
		return true;
	}

	public static int GetSelfTowerId()
	{
		return m_KiboBattleSceneManager.GetSelfTowerId();
	}

	public static int GetEnemyTowerId()
	{
		return m_KiboBattleSceneManager.GetEnemyTowerId();
	}

	public static EntityHandle GetWeatherEntity()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return AzurWorld.kiboRingSimulatorSceneMgr.GetWeatherEntity();
		}
		return AzurWorld.WorldMapMgr.TryGetEntity(1000014);
	}
}
