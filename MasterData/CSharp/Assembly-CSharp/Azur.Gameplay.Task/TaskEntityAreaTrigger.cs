using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityAreaTrigger : TaskEntityBase, ITaskStoryRangeEntryValidator
{
	public enum MissionTriggerExtraModuleType
	{
		None = 0,
		PlayStory = 1,
		CameraShake = 2,
		PlayMediaPackage = 4
	}

	private uint m_AreaUid;

	private bool m_PlayingStory;

	private bool m_Triggered;

	private bool m_NeedTrigger;

	private bool m_WaitSceneReady;

	private bool m_WaitReviveRangeRetry;

	private TaskStoryBattleContext m_StoryBattleContext;

	private TaskCondAreaTriggerData triggerData => GetContentData<TaskCondAreaTriggerData>();

	private string DebugTag => $"[TaskExec][Condition][AreaTrigger] taskId:{m_taskId} nodeId:{m_nodeId} index:{index}";

	public bool IsAutomaticRangeTrigger => true;

	public override void Creat()
	{
		base.Creat();
		m_PlayingStory = false;
		m_Triggered = false;
		m_NeedTrigger = false;
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
	}

	public override void Execute()
	{
		base.Execute();
		TryRegisterAreaTrigger();
		StepOver();
	}

	public override bool IsComplate()
	{
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = triggerData.count <= entityComplateValue;
		return m_isComplate;
	}

	public override void Complate()
	{
		CancelPreparedStoryBattleContext();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		UnregisterSceneReadyEvents();
		if (triggerData == null || triggerData.storyId != 0 || !HasPlayerControlStoryInCurrentNode(0L))
		{
			RemoveAreaTrigger();
		}
		base.Complate();
	}

	public override void Delete()
	{
		CancelPreparedStoryBattleContext();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		UnregisterSceneReadyEvents();
		RemoveAreaTrigger();
		base.Delete();
	}

	private void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		if (!IsComplate())
		{
			if (m_NeedTrigger)
			{
				SendServerMsgCompelete();
			}
			else if (!m_PlayingStory)
			{
				EnsureAreaTriggerOnObjectReady();
			}
		}
	}

	private void EnsureAreaTriggerOnObjectReady()
	{
		if (!m_PlayingStory && m_AreaUid == 0)
		{
			if (m_Triggered)
			{
				m_Triggered = false;
			}
			TryRegisterAreaTrigger();
		}
	}

	private void TryRegisterAreaTrigger()
	{
		if (m_AreaUid == 0 && triggerData != null && triggerData.configId > 0 && !IsComplate())
		{
			if (GameFlow.inLoading || !WorldSceneManager.IsLoadingComplete(null))
			{
				RegisterSceneReadyEvents();
				return;
			}
			UnregisterSceneReadyEvents();
			RegisterAreaTrigger();
		}
	}

	private void RegisterSceneReadyEvents()
	{
		if (!m_WaitSceneReady)
		{
			m_WaitSceneReady = true;
			GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, OnScenePrepared);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnScenePrepared);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		}
	}

	private void UnregisterSceneReadyEvents()
	{
		if (m_WaitSceneReady)
		{
			m_WaitSceneReady = false;
			GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, OnScenePrepared);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnScenePrepared);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		}
	}

	private void OnScenePrepared(EGameFlowEvent id, VarList args)
	{
		TryRegisterAreaTrigger();
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		TryRegisterAreaTrigger();
	}

	private void RegisterAreaTrigger()
	{
		if (m_AreaUid == 0 && triggerData != null && triggerData.configId > 0 && !IsComplate())
		{
			AzurWorld.areaManager.AddAreaCheck(triggerData.configId, out m_AreaUid, OnAreaIn);
		}
	}

	private void RemoveAreaTrigger()
	{
		if (m_AreaUid != 0)
		{
			AzurWorld.areaManager.RemoveAreaCheck(m_AreaUid);
			m_AreaUid = 0u;
		}
	}

	private void OnAreaIn(IAreaUint unit, bool isPlayerChange)
	{
		if (m_Triggered || m_PlayingStory || m_StoryBattleContext != null || IsComplate() || !IsControlHeroUnit(unit))
		{
			return;
		}
		if (HasPlayerControlStoryInCurrentNode(triggerData.storyId) && IsAllHeroDead())
		{
			m_WaitReviveRangeRetry = true;
			return;
		}
		if ((triggerData.extraModuleType & 2) != 0 || (triggerData.extraModuleType & 4) != 0)
		{
			ConsumeAreaTrigger();
			if ((triggerData.extraModuleType & 2) != 0)
			{
				TryCameraShake();
			}
			if ((triggerData.extraModuleType & 4) != 0)
			{
				TryPlayMediaPackage();
			}
			SendServerMsgCompelete();
			return;
		}
		if (triggerData.storyId == 0)
		{
			m_Triggered = true;
			SendServerMsgCompelete();
			return;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(triggerData.storyId);
		bool flag = data.rowOffset > 0;
		if (!flag || !TaskStoryBattlePolicy.IsPlayerControlStoryType(data.storyType))
		{
			PlayOriginalStory();
		}
		else if (TaskStoryBattleCoordinator.EvaluateAndPrepare(m_taskId, triggerData.storyId, flag, TaskStoryTriggerSource.TaskEntityAreaTrigger, out m_StoryBattleContext).Action != ETaskStoryBattleAction.Block)
		{
			TaskStoryBattleContext requestContext = m_StoryBattleContext;
			if (!TaskStoryBattleCoordinator.ExecuteOrDeferStory(requestContext, () =>
			{
				PlayPreparedStory(requestContext);
			}, () =>
			{
				OnDeferredStoryCancelled(requestContext);
			}))
			{
				CancelPreparedStoryBattleContext();
			}
		}
	}

	private void PlayPreparedStory(TaskStoryBattleContext requestContext)
	{
		m_PlayingStory = true;
		ConsumeAreaTrigger();
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		int callbackVersion = version;
		handler.PlayStory(triggerData.storyId.ToString(), isContinuous: false, null, null, (StoryReturnParam param) =>
		{
			TaskStoryBattleCoordinator.ConfirmStoryEnded(requestContext);
			OnPlayStoryOver(callbackVersion, param);
		}, null, (bool started) =>
		{
			OnStoryStartResult(requestContext, started);
		}, () => IsCurrentStoryRequest(callbackVersion) && TaskStoryBattleCoordinator.CanStartStory(requestContext));
	}

	private void PlayOriginalStory()
	{
		m_PlayingStory = true;
		ConsumeAreaTrigger();
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		int callbackVersion = version;
		handler.PlayStory(triggerData.storyId.ToString(), isContinuous: false, null, null, (StoryReturnParam param) =>
		{
			OnPlayStoryOver(callbackVersion, param);
		}, null, null, () => IsCurrentStoryRequest(callbackVersion));
	}

	private void OnDeferredStoryCancelled(TaskStoryBattleContext requestContext)
	{
		if (m_StoryBattleContext == requestContext)
		{
			m_WaitReviveRangeRetry = requestContext.CancelReason == ETaskStoryBattleCancelReason.HeroAllDead;
			m_StoryBattleContext = null;
		}
	}

	private bool IsAllHeroDead()
	{
		if (AzurWorld.TaskMgr != null)
		{
			return AzurWorld.TaskMgr.IsAllHeroDead;
		}
		return false;
	}

	private void OnTransferSceneEnd(EGameFlowEvent id, VarList args)
	{
		if (!m_WaitReviveRangeRetry)
		{
			return;
		}
		m_WaitReviveRangeRetry = false;
		if (!IsPlayerInStoryTriggerRange() || !AzurWorld.areaManager.TryGetAreaCheckInfo(m_AreaUid, out var info) || info.inAreaUnits == null)
		{
			return;
		}
		for (int i = 0; i < info.inAreaUnits.Count; i++)
		{
			IAreaUint areaUint = info.inAreaUnits.get_Item(i);
			if (areaUint != null && IsControlHeroUnit(areaUint))
			{
				OnAreaIn(areaUint, isPlayerChange: false);
				break;
			}
		}
	}

	public bool IsPlayerInStoryTriggerRange()
	{
		if (m_AreaUid == 0 || !AzurWorld.areaManager.TryGetAreaCheckInfo(m_AreaUid, out var info) || info.inAreaUnits == null)
		{
			return false;
		}
		for (int i = 0; i < info.inAreaUnits.Count; i++)
		{
			IAreaUint areaUint = info.inAreaUnits.get_Item(i);
			if (areaUint != null && IsControlHeroUnit(areaUint))
			{
				return true;
			}
		}
		return false;
	}

	private void ConsumeAreaTrigger()
	{
		m_Triggered = true;
		RemoveAreaTrigger();
	}

	private void OnStoryStartResult(TaskStoryBattleContext requestContext, bool started)
	{
		bool flag = m_StoryBattleContext == requestContext;
		TaskStoryBattleCoordinator.HandleStoryStartResult(requestContext, started);
		if (m_StoryBattleContext == requestContext)
		{
			m_StoryBattleContext = null;
		}
		if (!started && flag)
		{
			m_PlayingStory = false;
			m_Triggered = false;
			TryRegisterAreaTrigger();
		}
	}

	private bool IsCurrentStoryRequest(int callbackVersion)
	{
		if (version == callbackVersion && triggerData != null)
		{
			return !AzurWorld.TaskMgr.IsFullReconnectPending;
		}
		return false;
	}

	private void OnPlayStoryOver(int callbackVersion, StoryReturnParam param)
	{
		if (IsCurrentStoryRequest(callbackVersion))
		{
			m_PlayingStory = false;
			if (triggerData.storyTag <= 0 || triggerData.storyTag == param.EndTag)
			{
				SendServerMsgCompelete();
				return;
			}
			m_Triggered = false;
			TryRegisterAreaTrigger();
		}
	}

	private void CancelPreparedStoryBattleContext()
	{
		if (m_StoryBattleContext != null)
		{
			TaskStoryBattleCoordinator.Cancel(m_StoryBattleContext);
			m_StoryBattleContext = null;
		}
	}

	private bool IsControlHeroUnit(IAreaUint unit)
	{
		if (!(unit is HeroEntity heroEntity))
		{
			return false;
		}
		HeroEntity heroEntity2 = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2 == null || heroEntity2.data == null || heroEntity.data == null)
		{
			return false;
		}
		return heroEntity2.data.entityId == heroEntity.data.entityId;
	}

	private void SendServerMsgCompelete()
	{
		m_NeedTrigger = false;
		int callbackVersion = version;
		m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, triggerData.createNpcId, m_taskId, m_nodeId, index, (int errorcode, object msgdata) =>
		{
			OnTaskCompelete(callbackVersion, errorcode, msgdata);
		});
	}

	private void TryCameraShake()
	{
		int cameraShakeConfigId = triggerData.cameraShakeConfigId;
		if (cameraShakeConfigId <= 0)
		{
			return;
		}
		TDWorldCamera data = TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetData(cameraShakeConfigId);
		if (!(data == null) && CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
		{
			newBigWorldCameraTacticsManager.ClearShakeInfo();
			List<List<float>> positionShakeRange = data.GetPositionShakeRange();
			List<List<float>> positionFrequency = data.GetPositionFrequency();
			List<List<float>> rotationShakeRange = data.GetRotationShakeRange();
			List<List<float>> rotationFrequency = data.GetRotationFrequency();
			List<List<float>> offset = data.GetOffset();
			List<WorldCameraShakeInfo> list = new List<WorldCameraShakeInfo>();
			for (int i = 0; i < data.shakeType.Count; i++)
			{
				WorldCameraShakeInfo item = new WorldCameraShakeInfo
				{
					shakeType = (EWorldCameraShakeType)data.shakeType.get_Item(i),
					startTime = ((i < data.shakeStartTime.Count) ? data.shakeStartTime.get_Item(i) : 0f),
					shakeTime = ((i < data.shakeTime.Count) ? data.shakeTime.get_Item(i) : 0f),
					shakeRange = ((i < data.shakeRange.Count) ? data.shakeRange.get_Item(i) : 0f),
					frequency = ((i < data.frequency.Count) ? data.frequency.get_Item(i) : 0f),
					positionShakeRange = ((i < positionShakeRange.Count) ? positionShakeRange.get_Item(i).ToVec3() : Vector3.zero),
					positionFrequency = ((i < positionFrequency.Count) ? positionFrequency.get_Item(i).ToVec3() : Vector3.zero),
					rotationShakeRange = ((i < rotationShakeRange.Count) ? rotationShakeRange.get_Item(i).ToVec3() : Vector3.zero),
					rotationFrequency = ((i < rotationFrequency.Count) ? rotationFrequency.get_Item(i).ToVec3() : Vector3.zero),
					offset = ((i < offset.Count) ? offset.get_Item(i).ToVec3() : Vector3.zero),
					fadeOut = ((i < data.fadeOut.Count) ? data.fadeOut.get_Item(i) : 0f),
					damping = ((i < data.damping.Count) ? data.damping.get_Item(i) : 1f),
					battleDecayFactor = triggerData.cameraShakeBattleDecayFactor
				};
				list.Add(item);
			}
			newBigWorldCameraTacticsManager.SetShakeInfo(list);
		}
	}

	private void TryPlayMediaPackage()
	{
		if (triggerData.mediaPackPositions == null || triggerData.mediaPackPositions.Count <= 0)
		{
			return;
		}
		foreach (MediaPackPosProto mediaPackPosition in triggerData.mediaPackPositions)
		{
			if (!string.IsNullOrEmpty(mediaPackPosition.mediaPackName))
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskPlayMediaPack, VarList.Get() < mediaPackPosition.mediaPackName < mediaPackPosition.playDuration < mediaPackPosition.pos.ToVector3() < mediaPackPosition.loopPlay);
			}
		}
	}

	private void OnTaskCompelete(int callbackVersion, int errorcode, object msgdata)
	{
		if (callbackVersion == version && triggerData != null && !AzurWorld.TaskMgr.IsFullReconnectPending && errorcode != 0)
		{
			m_NeedTrigger = true;
			m_Triggered = false;
			TryRegisterAreaTrigger();
		}
	}
}
