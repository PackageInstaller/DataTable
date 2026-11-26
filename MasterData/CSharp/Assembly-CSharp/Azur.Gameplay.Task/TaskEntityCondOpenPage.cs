using System;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BlackMask;
using Lens.Gameplay.UI.Manager.Reward;

namespace Azur.Gameplay.Task;

public class TaskEntityCondOpenPage : TaskEntityBase
{
	private string m_pageName;

	private bool m_isCloseOver;

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		CancelWaitPageRecovery();
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TriggerOver);
	}

	public void TriggerOver()
	{
		TaskCondOpenPageData contentData = GetContentData<TaskCondOpenPageData>();
		if (contentData == null)
		{
			return;
		}
		m_pageName = contentData.openPageName;
		m_isCloseOver = contentData.isCloseOver;
		if (contentData.isClosePageMask)
		{
			WorldAdapter.RegisterPageOpenCallBack(m_taskId, m_nodeId, index, OnPageOpened);
		}
		if (contentData.autoOpen)
		{
			WorldAdapter.TaskOpenPage(m_pageName, m_taskId, m_nodeId, index, isOver: false, null, OnPageClosedOrHide);
		}
		else if (contentData.isCloseOver)
		{
			WorldAdapter.RegisterParamCallBack(m_taskId, m_nodeId, index, OnPageClosedOrHide);
			if (!TryCompleteOpenedPetPage(contentData))
			{
				StartWaitPageRecovery(contentData);
			}
		}
		else
		{
			CompleteOpenPageCondition(contentData);
		}
	}

	public void OnPageClosedOrHide(string pageName)
	{
		TaskCondOpenPageData contentData = GetContentData<TaskCondOpenPageData>();
		if (contentData == null)
		{
			return;
		}
		if (m_isCloseOver)
		{
			if (m_pageName.MEquals(pageName))
			{
				CompleteOpenPageCondition(contentData);
			}
		}
		else
		{
			CompleteOpenPageCondition(contentData);
		}
	}

	public void OnPageOpened(string pageName)
	{
		TaskCondOpenPageData contentData = GetContentData<TaskCondOpenPageData>();
		if (contentData != null)
		{
			TryClosePageMaskOnPageOpen(contentData, pageName);
		}
	}

	private void CompleteOpenPageCondition(TaskCondOpenPageData data)
	{
		CancelWaitPageRecovery();
		WorldAdapter.UnRegisterParamCallBack(m_taskId, m_nodeId, index);
		WorldAdapter.UnRegisterPageOpenCallBack(m_taskId, m_nodeId, index);
		m_taskStore.ReqDoTaskStep(data.conditionId, m_taskId, m_taskId);
		StepOver();
	}

	private void StartWaitPageRecovery(TaskCondOpenPageData data)
	{
		(m_taskCore?.GetBaseHandle<TaskWaitPageRecoveryHandler>())?.Start(data, m_taskId, m_nodeId, index);
	}

	private bool TryCompleteOpenedPetPage(TaskCondOpenPageData data)
	{
		TaskDataHandler dataHandler = m_taskCore?.GetBaseHandle<TaskDataHandler>();
		if (!TaskPetConditionHelper.IsTaskPetPageTarget(data, dataHandler, m_taskId, m_nodeId))
		{
			return false;
		}
		if (ActWaitHelper.CheckPageWaitOpen(data.openPageName))
		{
			return false;
		}
		EUIStatus pageStatus = UIManager.GetPageStatus(data.openPageName);
		if (pageStatus != EUIStatus.None && pageStatus != EUIStatus.Closed)
		{
			return false;
		}
		if (TaskPetConditionHelper.TryGetTaskPetGuid(dataHandler, m_taskId, m_nodeId, out var petGuid))
		{
			RewardManager rewardManager = AzurWorld.RewardManager;
			if (rewardManager != null && rewardManager.HasTaskPetPageOpened(petGuid))
			{
				CompleteOpenPageCondition(data);
				return true;
			}
		}
		return false;
	}

	private void CancelWaitPageRecovery()
	{
		(m_taskCore?.TryGetBaseHandle<TaskWaitPageRecoveryHandler>())?.Cancel(m_taskId, m_nodeId, index);
	}

	private void TryClosePageMaskOnPageOpen(TaskCondOpenPageData data, string pageName)
	{
		if (data.isClosePageMask && m_pageName.MEquals(pageName))
		{
			BlackMaskManager.Instance.Close(EBlackMaskSource.TaskBlack, "TaskCondOpenPage");
			WorldAdapter.UnRegisterPageOpenCallBack(m_taskId, m_nodeId, index);
		}
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		CancelWaitPageRecovery();
		base.Complate();
	}

	public override void Delete()
	{
		WorldAdapter.UnRegisterParamCallBack(m_taskId, m_nodeId, index);
		WorldAdapter.UnRegisterPageOpenCallBack(m_taskId, m_nodeId, index);
		m_pageName = string.Empty;
		CancelWaitPageRecovery();
		base.Delete();
	}
}
