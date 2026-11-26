using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI.BlackMask;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleStoryComponent : IDungeonComponent, IClass
{
	public const string MULTIPLE_VOTE_SKIP_STORY_COUNT_DOWN_TIME = "MULTIPLEVOTESKIPSTORYCOUNTDOWNTIME";

	public const float STORY_PREPARE_TIME = 1f;

	private bool m_IsReconnected;

	private int m_StoryID;

	private int m_RelativeWorldMapID;

	private int m_LoadingStoryID;

	private int m_PlayingStoryID;

	private float m_StoryStartTime;

	private bool m_IsWaitFlowEnd;

	private bool m_IsWaitEnemyGroupCreated;

	private EnemyGroupUnit m_WaitEnemyGroupUnit;

	private BlackMaskHandle m_WaitStoryMask;

	private int m_VoteNum;

	private float m_VoteLeftTime;

	private MultipleVoteSkipStepComponent m_VoteSkipStepComponent;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_VoteSkipStepComponent = null;
		RemoveListener();
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleStory;
	}

	public void Init(IDungeonComponentData data)
	{
		AddListener();
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
		if (data is MultipleStoryRefreshServerData multipleStoryRefreshServerData)
		{
			PlayStory(multipleStoryRefreshServerData.storyId, multipleStoryRefreshServerData.targetId, multipleStoryRefreshServerData.startTime);
		}
	}

	public void Update(float deltaTime)
	{
		if (m_VoteLeftTime > 0f)
		{
			m_VoteLeftTime = Mathf.Max(m_VoteLeftTime - deltaTime, 0f);
		}
		UpdateWaitEnemyGroupStarted();
	}

	public void Stop()
	{
		m_IsReconnected = false;
		m_StoryID = 0;
		m_LoadingStoryID = 0;
		m_PlayingStoryID = 0;
		CancelPendingStoryStart("DungeonStoryStop");
		if (m_RelativeWorldMapID != 0)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisibleForDungeonStory(show: true, m_RelativeWorldMapID, EEntityHideSource.PlayStory);
			m_RelativeWorldMapID = 0;
		}
	}

	public void Bind(MultipleVoteSkipStepComponent voteSkipStepComponent)
	{
		m_VoteSkipStepComponent = voteSkipStepComponent;
	}

	private void AddListener()
	{
		NetManager.AddListener(CSProtoIDType.SCProtoPlayerStoryStart, OnSyncPlayStory);
		NetManager.AddListener(CSProtoIDType.SCProtoPlayerStoryStop, OnSyncStopStory);
		NetManager.AddListener(CSProtoIDType.CSProtoEnterGame, OnEnterGame);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
	}

	private void RemoveListener()
	{
		NetManager.RemoveListener(CSProtoIDType.SCProtoPlayerStoryStart, OnSyncPlayStory);
		NetManager.RemoveListener(CSProtoIDType.SCProtoPlayerStoryStop, OnSyncStopStory);
		NetManager.RemoveListener(CSProtoIDType.CSProtoEnterGame, OnEnterGame);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
	}

	private void RefreshPlayerPosByStoryParam(StoryReturnParam param)
	{
		if (param.CharacterInfos == null)
		{
			return;
		}
		int playerTeamIndex = PlayerUnitHelper.GetPlayerTeamIndex();
		List<StoryReturnCharacterInfo> list = AzurCollectionPool<List<StoryReturnCharacterInfo>, StoryReturnCharacterInfo>.Get();
		list.Clear();
		List<StoryReturnCharacterInfo> list2 = AzurCollectionPool<List<StoryReturnCharacterInfo>, StoryReturnCharacterInfo>.Get();
		list2.Clear();
		foreach (StoryReturnCharacterInfo characterInfo in param.CharacterInfos)
		{
			if (characterInfo.CharacterType == StoryCharacterType.kMultipleHero)
			{
				list.Add(characterInfo);
			}
			if (characterInfo.CharacterType == StoryCharacterType.kMultiplePet)
			{
				list2.Add(characterInfo);
			}
		}
		if (playerTeamIndex >= 0 && playerTeamIndex < list.Count)
		{
			StoryReturnCharacterInfo storyReturnCharacterInfo = list.get_Item(playerTeamIndex);
			if (WorldSceneManager.FindNearestNavPoint(storyReturnCharacterInfo.worldPosition, out var _nearest, 5f) && EntityManager.ControllingEntity.entity != null && EntityManager.ControllingEntity.entity is HeroEntity heroEntity)
			{
				heroEntity.SafeSetPosition(_nearest);
				if (storyReturnCharacterInfo.IsEnableRot)
				{
					heroEntity.SetRotation(Quaternion.Euler(storyReturnCharacterInfo.worldRotation));
				}
				if (storyReturnCharacterInfo.IsEnableScale)
				{
					heroEntity.SetScale(storyReturnCharacterInfo.Scale);
				}
				(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetCameraDirectionToCharacterOrientation();
			}
		}
		list.Clear();
		AzurCollectionPool<List<StoryReturnCharacterInfo>, StoryReturnCharacterInfo>.Release(list);
		if (playerTeamIndex >= 0 && playerTeamIndex < list2.Count)
		{
			StoryReturnCharacterInfo storyReturnCharacterInfo2 = list2.get_Item(playerTeamIndex);
			if (WorldSceneManager.FindNearestNavPoint(storyReturnCharacterInfo2.worldPosition, out var _nearest2, 5f))
			{
				if (EntityManager.ControllingPetEntity == null || !EntityManager.ControllingPetEntity.IsValid())
				{
					return;
				}
				PetEntity entity = EntityManager.ControllingPetEntity.GetEntity<PetEntity>();
				if (entity == null || !entity.GetPetHideShowIcon())
				{
					return;
				}
				entity.SafeSetPosition(_nearest2);
				if (storyReturnCharacterInfo2.IsEnableRot)
				{
					entity.SetRotation(Quaternion.Euler(storyReturnCharacterInfo2.worldRotation));
				}
				if (storyReturnCharacterInfo2.IsEnableScale)
				{
					entity.SetScale(storyReturnCharacterInfo2.Scale);
				}
			}
		}
		list2.Clear();
		AzurCollectionPool<List<StoryReturnCharacterInfo>, StoryReturnCharacterInfo>.Release(list2);
	}

	private void OnEnterGame(int msgid, object protodata)
	{
		if (protodata is SCEnterGame { reconnect: not false, data: not null })
		{
			m_IsReconnected = true;
		}
	}

	private void OnSyncPlayStory(int msgid, object protodata)
	{
		if (!m_IsReconnected)
		{
			SCPlayerStoryStart sCPlayerStoryStart = protodata as SCPlayerStoryStart;
			PlayStory((int)sCPlayerStoryStart.storyId, (int)sCPlayerStoryStart.targetId, sCPlayerStoryStart.startTime);
		}
	}

	private void PlayStory(int storyId, int targetId, uint startTime)
	{
		bool flag = m_StoryID != storyId || m_RelativeWorldMapID != targetId;
		m_RelativeWorldMapID = targetId;
		m_StoryID = storyId;
		m_StoryStartTime = (float)(TimeUtility.NowServer - (double)startTime);
		m_StoryStartTime = Mathf.Max(0f, m_StoryStartTime - 1f);
		if ((m_IsWaitFlowEnd || m_IsWaitEnemyGroupCreated) & flag)
		{
			CancelPendingStoryStart("StoryChanged");
		}
		if (GameFlow.inLoading)
		{
			m_IsWaitFlowEnd = true;
		}
		else
		{
			ProcessStoryStart();
		}
	}

	private void OnFlowComplete(EGameFlowEvent id, VarList args)
	{
		if (m_IsWaitFlowEnd)
		{
			m_IsWaitFlowEnd = false;
			ProcessStoryStart();
		}
	}

	private void ProcessStoryStart()
	{
		if (NeedWaitEnemyGroupCreated(m_RelativeWorldMapID))
		{
			BeginWaitEnemyGroup();
		}
		else
		{
			PlayStoryImmediate();
		}
	}

	private void PlayStoryImmediate()
	{
		m_IsWaitEnemyGroupCreated = false;
		StartStoryPlay();
	}

	private void StartStoryPlay()
	{
		StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam
		{
			redirectActionOnClickSkipBtn = OnStoryClickSkipBtn,
			isMultipleSetHeroPosition = true,
			isStartMaskFadeIn = false
		};
		TDWorldmap data = TDWorldmapTable.GetData(m_RelativeWorldMapID, AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			storyCallPlayParam.playPosition = data.Position;
			storyCallPlayParam.playRotation = data.Rotation;
			AzurWorld.visbleMgr.SetWorldObjectVisibleForDungeonStory(show: false, m_RelativeWorldMapID, EEntityHideSource.PlayStory);
			WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(m_RelativeWorldMapID);
			if (worldMapUnit != null && worldMapUnit.Group != null && worldMapUnit.Group.IsAllEnemyEntityCreated())
			{
				AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, m_RelativeWorldMapID, EEntityHideSource.DungeonPreloadHide);
			}
		}
		m_LoadingStoryID = m_StoryID;
		AzurWorld.StoryMgr.PlayStory(m_StoryID, sectionBeginCb: OnStoryLoadComplete, storyRealEndCallback: OnStoryRealEnd, isContinuous: false, loadCompleteCb: null, sectionEndCb: null, param: storyCallPlayParam);
		CloseWaitStoryMask("PlayStoryStarted");
		AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon)?.Pause();
	}

	private void UpdateWaitEnemyGroupStarted()
	{
		if (m_IsWaitEnemyGroupCreated && m_WaitEnemyGroupUnit == null)
		{
			EnemyGroupUnit worldEnemyGroup = GetWorldEnemyGroup(m_RelativeWorldMapID);
			if (worldEnemyGroup != null)
			{
				SubscribeEnemyGroup(worldEnemyGroup);
			}
		}
	}

	private EnemyGroupUnit GetWorldEnemyGroup(int worldMapId)
	{
		return AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(worldMapId)?.Group;
	}

	private bool NeedWaitEnemyGroupCreated(int worldMapId)
	{
		if (worldMapId <= 0)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data.rowOffset <= 0 || data.spawnerId <= 0)
		{
			return false;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2.rowOffset <= 0)
		{
			return false;
		}
		if (data2.ObjectType != EWorldObjectType.FixedEnemies && data2.ObjectType != EWorldObjectType.RandomEnemies && data2.ObjectType != EWorldObjectType.AffixBoss)
		{
			return false;
		}
		EnemyGroupUnit worldEnemyGroup = GetWorldEnemyGroup(worldMapId);
		if (worldEnemyGroup != null)
		{
			return !worldEnemyGroup.IsAllEnemyEntityCreated();
		}
		return true;
	}

	private void BeginWaitEnemyGroup()
	{
		if (!m_IsWaitEnemyGroupCreated)
		{
			m_IsWaitEnemyGroupCreated = true;
			ShowWaitStoryMask();
			EnemyGroupUnit worldEnemyGroup = GetWorldEnemyGroup(m_RelativeWorldMapID);
			if (worldEnemyGroup != null)
			{
				SubscribeEnemyGroup(worldEnemyGroup);
			}
		}
	}

	private void ShowWaitStoryMask()
	{
		if (m_WaitStoryMask == null || m_WaitStoryMask.State == EBlackMaskState.Closed || m_WaitStoryMask.State == EBlackMaskState.Cancelled)
		{
			m_WaitStoryMask = null;
			TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(m_StoryID);
			BlackMaskRequest request = BlackMaskHelper.CreateDungeonEnemyPreloadMask(data != null && data.inBlack > 0);
			m_WaitStoryMask = BlackMaskManager.Instance.Play(request);
		}
	}

	private void SubscribeEnemyGroup(EnemyGroupUnit enemyGroup)
	{
		if (enemyGroup != null && m_WaitEnemyGroupUnit != enemyGroup)
		{
			UnsubscribeEnemyGroup();
			m_WaitEnemyGroupUnit = enemyGroup;
			enemyGroup.EventOnAllEnemyCreated.Add(OnEnemyGroupAllEnemyCreated);
			if (enemyGroup.IsAllEnemyEntityCreated())
			{
				OnEnemyGroupAllEnemyCreated(enemyGroup);
			}
		}
	}

	private void UnsubscribeEnemyGroup()
	{
		if (m_WaitEnemyGroupUnit != null)
		{
			m_WaitEnemyGroupUnit.EventOnAllEnemyCreated.Remove(OnEnemyGroupAllEnemyCreated);
			m_WaitEnemyGroupUnit = null;
		}
	}

	private void OnEnemyGroupAllEnemyCreated(EnemyGroupUnit enemyGroup)
	{
		if (m_IsWaitEnemyGroupCreated && enemyGroup != null && enemyGroup.ObjID == m_RelativeWorldMapID)
		{
			m_IsWaitEnemyGroupCreated = false;
			UnsubscribeEnemyGroup();
			PlayStoryImmediate();
		}
	}

	private void CancelPendingStoryStart(string reason)
	{
		m_IsWaitFlowEnd = false;
		m_IsWaitEnemyGroupCreated = false;
		UnsubscribeEnemyGroup();
		CloseWaitStoryMask(reason);
	}

	private void CloseWaitStoryMask(string reason)
	{
		if (m_WaitStoryMask != null)
		{
			BlackMaskHandle waitStoryMask = m_WaitStoryMask;
			m_WaitStoryMask = null;
			waitStoryMask.Close(reason);
		}
	}

	private void OnSyncStopStory(int msgid, object protodata)
	{
		int storyId = (int)(protodata as SCPlayerStoryStop).storyId;
		bool flag = (m_IsWaitFlowEnd || m_IsWaitEnemyGroupCreated) && m_StoryID == storyId;
		bool flag2 = (m_LoadingStoryID == storyId || m_PlayingStoryID == storyId) | flag;
		if (!m_IsReconnected || flag2)
		{
			if (flag)
			{
				CancelPendingStoryStart("ServerStopStory");
			}
			else if (m_LoadingStoryID == storyId)
			{
				m_LoadingStoryID = 0;
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon)?.ResumeCountDownNow();
			}
			else if (m_PlayingStoryID == storyId)
			{
				AzurWorld.StoryMgr.Stop();
			}
		}
	}

	private void OnStoryLoadComplete(StoryReturnParam param)
	{
		if (m_LoadingStoryID == 0)
		{
			AzurWorld.StoryMgr.Stop();
			return;
		}
		m_LoadingStoryID = 0;
		m_PlayingStoryID = m_StoryID;
	}

	private void OnStoryRealEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		OnStoryEndCameraBlend(param.endParam);
		RefreshPlayerPosByStoryParam(param.endParam);
		AzurWorld.visbleMgr.SetWorldObjectVisibleForDungeonStory(show: true, m_RelativeWorldMapID, EEntityHideSource.PlayStory);
		CSPlayerStoryStop cSPlayerStoryStop = ProtoFactory.Get<CSPlayerStoryStop>();
		cSPlayerStoryStop.storyId = (uint)m_StoryID;
		cSPlayerStoryStop.op = 1u;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerStoryStop, cSPlayerStoryStop, null, isMask: false);
		if (m_PlayingStoryID != 0)
		{
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon)?.ResumeCountDownNow();
			m_PlayingStoryID = 0;
		}
	}

	private void OnStoryClickSkipBtn()
	{
		if (m_VoteSkipStepComponent != null)
		{
			m_VoteSkipStepComponent.Vote2SkipStory(m_StoryID);
		}
	}

	private void OnStoryEndCameraBlend(StoryReturnParam param)
	{
		if (param == null)
		{
			return;
		}
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain != null && mainCameraBrain.ActiveVirtualCamera != null && param.SkipTag == 0 && param.CameraBlendTag == 1)
		{
			TimelineOverCameraTacticsManager timelineOverCameraTacticsManager = CameraManager.CreateTimelineOverCameraTactics(mainCameraBrain.ActiveVirtualCamera.VirtualCameraGameObject);
			timelineOverCameraTacticsManager.SetEnabled(isEnable: true);
			if (param.CameraBlendCurve.keys.Length > 1)
			{
				timelineOverCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					IsValid = true,
					m_Style = CinemachineBlendDefinition.Style.Custom,
					m_Time = (float)param.CameraBlendTimeMs / 1000f,
					m_CustomCurve = param.CameraBlendCurve
				};
			}
		}
		if (param.CameraResetTag == 1)
		{
			(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetCameraDirectionToCharacterOrientation();
		}
	}
}
