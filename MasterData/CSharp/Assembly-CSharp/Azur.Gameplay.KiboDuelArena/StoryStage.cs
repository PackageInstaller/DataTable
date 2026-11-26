using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Story;
using Lens.Gameplay.Tools.MagicaCloth;
using Lens.Gameplay.UI;
using MagicaCloth2;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.KiboDuelArena;

public class StoryStage : BaseStage
{
	private bool m_IsPlayingStory;

	private bool m_IsWin = true;

	private int m_TimerId;

	private KiboDuelArenaStingerStage m_StoryStageType;

	private bool m_IsFirstStoryPresentationCompleted;

	public override EKiboDuelStageType StageType => EKiboDuelStageType.Story;

	public override void OnEnter()
	{
		base.OnEnter();
		m_IsPlayingStory = false;
		m_IsWin = true;
		m_TimerId = 0;
		m_StoryStageType = KiboDuelArenaStingerStage.KiboDuelArenaStingerStageInvalid;
		m_IsFirstStoryPresentationCompleted = false;
		SetActorEntitiesMoveSyncBlock(value: true);
		PerformStory();
	}

	public override void OnExit()
	{
		if (m_IsPlayingStory)
		{
			AzurWorld.StoryMgr.Stop();
			m_IsPlayingStory = false;
			return;
		}
		if (m_TimerId != 0)
		{
			TimerMgr.instance.Stop(m_TimerId);
			m_TimerId = 0;
			if (m_StoryStageType == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFirst && AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
			{
				RecoverSkippedFirstStory();
			}
		}
		SetActorEntitiesMoveSyncBlock(value: false);
	}

	private void SetActorEntitiesMoveSyncBlock(bool value)
	{
		EntityHandle myPlayerControllingEntity = AzurWorld.KiboDuelArenaMgr.GetMyPlayerControllingEntity();
		EntityHandle enemyPlayerControllingEntity = AzurWorld.KiboDuelArenaMgr.GetEnemyPlayerControllingEntity();
		SetHeroMoveSyncBlock(myPlayerControllingEntity, value);
		SetHeroMoveSyncBlock(enemyPlayerControllingEntity, value);
		Dictionary<int, ulong> firstPickInfo = StoreManager.GetStore<KiboArenaStore>().firstPickInfo;
		int myPlayerId = (int)AzurWorld.playerMgr.myPlayerId;
		int enemyId = StoreManager.GetStore<KiboArenaStore>().enemyId;
		if (firstPickInfo.TryGetValue(myPlayerId, out var value2) && value2 != 0L)
		{
			EntityHandle kiboBySourcePetGuid = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value2);
			if (kiboBySourcePetGuid != null)
			{
				SetKiboMoveSyncBlock(kiboBySourcePetGuid, value);
			}
		}
		if (firstPickInfo.TryGetValue(enemyId, out value2) && value2 != 0L)
		{
			EntityHandle kiboBySourcePetGuid2 = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value2);
			if (kiboBySourcePetGuid2 != null)
			{
				SetKiboMoveSyncBlock(kiboBySourcePetGuid2, value);
			}
		}
	}

	private void SetHeroMoveSyncBlock(EntityHandle eh, bool value)
	{
		if (eh != null && eh.IsValid())
		{
			HeroEntity entity = eh.GetEntity<HeroEntity>();
			if (entity != null)
			{
				entity.data.controlProperty.blockMoveSync = value;
			}
		}
	}

	private void SetKiboMoveSyncBlock(EntityHandle eh, bool value)
	{
		if (eh != null && eh.IsValid())
		{
			KiBoEntity entity = eh.GetEntity<KiBoEntity>();
			if (entity != null)
			{
				entity.data.controlProperty.blockMoveSync = value;
			}
		}
	}

	private void PerformStory()
	{
		TDKiboDuelMap tdKiboDuelMap = AzurWorld.KiboDuelArenaMgr.GetMapData().tdKiboDuelMap;
		KiboDuelArenaStingerStage storyStage = AzurWorld.KiboDuelArenaMgr.GetRuntimeData().storyStageType;
		m_StoryStageType = storyStage;
		int storyId = storyStage switch
		{
			KiboDuelArenaStingerStage.KiboDuelArenaStingerStageStart => 0, 
			KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFirst => tdKiboDuelMap.kiboEnterStoryID, 
			KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFinish => tdKiboDuelMap.duelEndStoryID, 
			_ => 0, 
		};
		StoryCallPlayParam callParam = new StoryCallPlayParam();
		if (storyStage == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFinish)
		{
			callParam.playPosition = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
			switch (AzurWorld.KiboDuelArenaMgr.KiboDuelArenaResultInfo.result)
			{
			case KiboDuelFinType.KiboDuelFinDraw:
				storyId++;
				m_IsWin = false;
				break;
			case KiboDuelFinType.KiboDuelFinCamp1Win:
				if (KiboDuelDefine.SelfCamp == ECampType.Red)
				{
					storyId++;
					m_IsWin = false;
				}
				break;
			case KiboDuelFinType.KiboDuelFinCamp2Win:
				if (KiboDuelDefine.SelfCamp == ECampType.Blue)
				{
					storyId++;
					m_IsWin = false;
				}
				break;
			}
			m_TimerId = TimerMgr.instance.Once((float f) =>
			{
				m_TimerId = 0;
				m_IsPlayingStory = true;
				if (storyId > 0)
				{
					AzurWorld.StoryMgr.PlayStory(storyId, (bool isOk, StoryRealEndCallbackParam endParam) =>
					{
						OnStoryEnd(isOk, endParam, storyStage);
					}, isContinuous: false, null, null, null, callParam);
				}
				if (!m_IsWin)
				{
					BiologyAvatar biologyAvatar = AzurWorld.KiboDuelArenaMgr.GetMyPlayerControllingEntity()?.GetEntity<AliveEntity>()?.biologyAvatar;
					if (biologyAvatar != null)
					{
						IMagicaCloth[] componentsInChildren = biologyAvatar.GetComponentsInChildren<IMagicaCloth>(includeInactive: true);
						for (int num = 0; num < componentsInChildren.Length; num++)
						{
							StoryRuntimeHelper.TryUpdateMagicaCloth(componentsInChildren[num]);
						}
						MagicaBoneSpring[] componentsInChildren2 = biologyAvatar.GetComponentsInChildren<MagicaBoneSpring>(includeInactive: true);
						foreach (MagicaBoneSpring obj in componentsInChildren2)
						{
							obj.gameObject.SetActive(value: false);
							obj.enabled = false;
						}
						HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs2 = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
						heroSetIKWeightTransmitArgs2.weight = 0f;
						AzurWorld.KiboDuelArenaMgr.GetMyPlayerControllingEntity()?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs2);
						heroSetIKWeightTransmitArgs2.Free();
					}
				}
				UIManager.Close("PageCommonSettlement");
			}, 2.9f);
		}
		else if (storyId > 0)
		{
			if (storyStage == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFirst)
			{
				callParam.isStartMaskFadeIn = false;
				callParam.playPosition = KiboDuelAPI.GetMapData().GetAreaCenterPos();
				callParam.playRotation = Quaternion.LookRotation(KiboDuelAPI.GetMapData().GetDir(KiboDuelDefine.SelfCamp));
				Dictionary<int, ulong> firstPickInfo = StoreManager.GetStore<KiboArenaStore>().firstPickInfo;
				int myPlayerId = (int)AzurWorld.playerMgr.myPlayerId;
				int enemyId = StoreManager.GetStore<KiboArenaStore>().enemyId;
				HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
				heroSetIKWeightTransmitArgs.weight = 0f;
				AzurWorld.KiboDuelArenaMgr.GetMyPlayerControllingEntity()?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
				AzurWorld.KiboDuelArenaMgr.GetEnemyPlayerControllingEntity()?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
				heroSetIKWeightTransmitArgs.Free();
				if (firstPickInfo.TryGetValue(myPlayerId, out var value) && value != 0L)
				{
					KiBoEntity kiBoEntity = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value)?.GetEntity<KiBoEntity>();
					kiBoEntity?.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.KiboPerformance, EEffectHiddenType.BackGround, 7);
					kiBoEntity?.m_outLineEffect.effect?.gameObject.SetActive(value: false);
				}
				if (firstPickInfo.TryGetValue(enemyId, out value) && value != 0L)
				{
					KiBoEntity kiBoEntity2 = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value)?.GetEntity<KiBoEntity>();
					kiBoEntity2?.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.KiboPerformance, EEffectHiddenType.BackGround, 7);
					kiBoEntity2?.m_outLineEffect.effect?.gameObject.SetActive(value: false);
				}
			}
			m_TimerId = TimerMgr.instance.Once((float f) =>
			{
				m_IsPlayingStory = true;
				AzurWorld.StoryMgr.PlayStory(storyId, (bool isOk, StoryRealEndCallbackParam endParam) =>
				{
					OnStoryEnd(isOk, endParam, storyStage);
				}, isContinuous: false, null, null, null, callParam);
				if (storyStage == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFirst)
				{
					AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.OnPlayInitSummonStory);
				}
			}, 4f);
		}
		else
		{
			MJLog.LogError("[StoryStage] Can not find story:{0}. Please check table config.", storyId, ELogModule.KiboArena);
		}
	}

	private void OnStoryEnd(bool isOk, StoryRealEndCallbackParam endParam, KiboDuelArenaStingerStage storyStageType)
	{
		m_IsPlayingStory = false;
		if (storyStageType == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFirst)
		{
			CompleteFirstStoryPresentation(storySkipped: false);
		}
		SetActorEntitiesMoveSyncBlock(value: false);
	}

	private void RecoverSkippedFirstStory()
	{
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.OnPlayInitSummonStory);
		CompleteFirstStoryPresentation(storySkipped: true);
		AudioManager.Play("Set_State_GamePlay_Qibo_Ring_PVP_Battle");
	}

	private bool CompleteFirstStoryPresentation(bool storySkipped)
	{
		if (m_IsFirstStoryPresentationCompleted)
		{
			return true;
		}
		m_IsFirstStoryPresentationCompleted = true;
		KiboDuelSceneData mapData = KiboDuelAPI.GetMapData();
		if (mapData == null)
		{
			MJLog.LogError("[StoryStage] Complete first story presentation failed: map data is null. storySkipped:{0}", storySkipped, ELogModule.KiboArena);
			AzurWorld.KiboArenaSystemMgr.DispatchMainUIShow();
			return false;
		}
		TDKiboDuelMap tdKiboDuelMap = mapData.tdKiboDuelMap;
		TDWorldPosPath data = TDWorldPosPathTable.GetData(tdKiboDuelMap.prefabID, tdKiboDuelMap.summonPos1.get_Item(1), tdKiboDuelMap.summonPos1.get_Item(2));
		TDWorldPosPath data2 = TDWorldPosPathTable.GetData(tdKiboDuelMap.prefabID, tdKiboDuelMap.summonPos2.get_Item(1), tdKiboDuelMap.summonPos2.get_Item(2));
		Dictionary<int, ulong> firstPickInfo = StoreManager.GetStore<KiboArenaStore>().firstPickInfo;
		int myPlayerId = (int)AzurWorld.playerMgr.myPlayerId;
		int enemyId = StoreManager.GetStore<KiboArenaStore>().enemyId;
		Vector3 vector = data.posPoint.ToVec3();
		Vector3 vector2 = data2.posPoint.ToVec3();
		if (KiboDuelDefine.SelfCamp == ECampType.Red)
		{
			vector = data2.posPoint.ToVec3();
			vector2 = data.posPoint.ToVec3();
		}
		if (firstPickInfo.TryGetValue(myPlayerId, out var value) && value != 0L)
		{
			KiBoEntity kiBoEntity = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value)?.GetEntity<KiBoEntity>();
			if (kiBoEntity != null)
			{
				kiBoEntity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.KiboPerformance, EEffectHiddenType.BackGround, 7);
				kiBoEntity.data.SetPosition(vector);
				kiBoEntity.data.SetRotation(Quaternion.LookRotation(vector2 - vector));
				kiBoEntity.m_outLineEffect.effect?.gameObject.SetActive(value: true);
				kiBoEntity.data.animator.CrossFadeContinuous(null);
				kiBoEntity.data.animator.Play("Idle");
			}
		}
		if (firstPickInfo.TryGetValue(enemyId, out value) && value != 0L)
		{
			KiBoEntity kiBoEntity2 = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value)?.GetEntity<KiBoEntity>();
			if (kiBoEntity2 != null)
			{
				kiBoEntity2.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.KiboPerformance, EEffectHiddenType.BackGround, 7);
				kiBoEntity2.data.SetPosition(vector2);
				kiBoEntity2.data.SetRotation(Quaternion.LookRotation(vector - vector2));
				kiBoEntity2.m_outLineEffect.effect?.gameObject.SetActive(value: true);
				kiBoEntity2.data.animator.CrossFadeContinuous(null);
				kiBoEntity2.data.animator.Play("Idle");
			}
		}
		AzurWorld.KiboArenaSystemMgr.DispatchMainUIShow();
		return true;
	}
}
