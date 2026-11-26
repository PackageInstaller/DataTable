using System.Collections.Generic;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Task;

public class TaskEntityFractalPetCatch : TaskEntityBase
{
	private int m_StoryIndex;

	private bool m_TriggerPetcatchEnd;

	private bool m_IsDeleted;

	private long m_FractalQueueId = -1L;

	public override void Creat()
	{
		m_IsDeleted = false;
		base.Creat();
		RegisterEvent();
	}

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TriggerOver);
		StepOver();
	}

	private void TriggerOver()
	{
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			ulong petGuid;
			if (CheckComplete())
			{
				ShowStory();
			}
			else if (TaskPetConditionHelper.TryGetFractalPetGuid(GetContentData<TaskCondFractalPetCatchData>(), out petGuid))
			{
				OnActFractalComplete(obj: true);
			}
			else
			{
				SetTaskContent();
			}
		}
	}

	private bool CheckComplete()
	{
		return m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index) >= 1;
	}

	public override bool IsComplate()
	{
		return m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index) >= 2;
	}

	public override void Delete()
	{
		if (!m_IsDeleted)
		{
			m_IsDeleted = true;
			UnregisterEvent();
			long fractalQueueId = m_FractalQueueId;
			m_FractalQueueId = -1L;
			if (fractalQueueId >= 0)
			{
				AzurWorld.actWaitMgr.StopFractalQueue(fractalQueueId, forceStop: true);
			}
			m_StoryIndex = 0;
			m_TriggerPetcatchEnd = false;
			RemoveEnemiesGroup();
			base.Delete();
		}
	}

	private void RegisterEvent()
	{
		UnregisterEvent();
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnPetCatchEnd, OnPetCatchEnd);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, Reconnected);
	}

	private void UnregisterEvent()
	{
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnPetCatchEnd, OnPetCatchEnd);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, Reconnected);
	}

	private void OnPetCatchEnd(EActWait id, VarList args)
	{
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending && args.GetBool(0))
		{
			m_TriggerPetcatchEnd = true;
			OnActFractalComplete(obj: true);
		}
	}

	private void Reconnected(EGameConnectStatus id, VarList args)
	{
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending && (m_TriggerPetcatchEnd || TaskPetConditionHelper.TryGetFractalPetGuid(GetContentData<TaskCondFractalPetCatchData>(), out var _)))
		{
			OnActFractalComplete(obj: true);
		}
	}

	private void RemoveEnemiesGroup()
	{
		TaskCondFractalPetCatchData contentData = GetContentData<TaskCondFractalPetCatchData>();
		m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(contentData.enemyData, m_taskId);
	}

	private void SetTaskContent()
	{
		TaskCondFractalPetCatchData contentData = GetContentData<TaskCondFractalPetCatchData>();
		m_taskCore.GetBaseHandle<TaskObjectControlHandler>().CreateTaskNpc(contentData.enemyData, m_taskId);
		List<ActWaitGroupData> cacheHandle = AzurWorld.actWaitMgr.GetCacheHandle(EActWaitCreateOrigin.FractalOrigin);
		ActWaitHelper.InsertOriginData<ActWaitGroupData>(cacheHandle, EActWaitCreateOrigin.FractalOrigin, EActWaitObjectType.PetCatchStart);
		ActFractalStory actFractalStory = ActWaitHelper.InsertOriginData<ActFractalStory>(cacheHandle, EActWaitCreateOrigin.FractalOrigin, EActWaitObjectType.PlayStory);
		if (contentData.storyIds != null)
		{
			actFractalStory.storyList.AddRange(contentData.storyIds);
		}
		ActWaitResumeData actWaitResumeData = ActWaitHelper.InsertOriginData<ActWaitResumeData>(cacheHandle, EActWaitCreateOrigin.FractalOrigin, EActWaitObjectType.PetCatchResume);
		actWaitResumeData.conditionId = contentData.conditionId;
		actWaitResumeData.taskId = m_taskId;
		actWaitResumeData.createNpcId = ((contentData.enemyData != null) ? TaskDerivedIdUtility.ToServerId(contentData.enemyData.createNpcId) : 0);
		actWaitResumeData.uniKey = contentData.uniKey;
		m_FractalQueueId = AzurWorld.actWaitMgr.CreateFractalQueue(cacheHandle, OnFractalQueueComplete);
	}

	private void OnFractalQueueComplete(bool result)
	{
		m_FractalQueueId = -1L;
		OnActFractalComplete(result);
	}

	private void OnActFractalComplete(bool obj)
	{
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			TaskCondFractalPetCatchData contentData = GetContentData<TaskCondFractalPetCatchData>();
			if (contentData.enemyData == null)
			{
				m_taskStore.ReqFractalSetp(contentData.conditionId, m_taskId, 0, contentData.uniKey, 2);
			}
			else
			{
				m_taskStore.ReqFractalSetp(contentData.conditionId, m_taskId, TaskDerivedIdUtility.ToServerId(contentData.enemyData.createNpcId), contentData.uniKey, 2);
			}
		}
	}

	private void ShowStory()
	{
		int num = GetContentData<TaskCondFractalPetCatchData>().storyIds.SafeGetDataSlient(m_StoryIndex, 0);
		if (num > 0)
		{
			int callbackVersion = version;
			AzurWorld.StoryMgr.PlayStory(num, (bool isOver, StoryRealEndCallbackParam param) =>
			{
				OnStoryEnd(callbackVersion, isOver, param);
			}, isContinuous: false, null, null, null, null, ignoreCheckRepeat: true, null, () => callbackVersion == version && !m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending);
		}
		else
		{
			OnActFractalComplete(obj: true);
		}
	}

	private void OnStoryEnd(int callbackVersion, bool arg1, StoryRealEndCallbackParam arg2)
	{
		if (callbackVersion == version && !m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_StoryIndex++;
			ShowStory();
		}
	}
}
