using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class EEPSerialGroupAction : EEPEntityGroupableAction
{
	private int m_CurrentRunningIndex = -1;

	private List<ICommonAction> m_CommonActionList;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_CommonActionList = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		TryCreateSubActions();
	}

	private void TryCreateSubActions()
	{
		EEPSerialGroupActionData configEEPData = GetConfigEEPData<EEPSerialGroupActionData>();
		if (configEEPData == null)
		{
			return;
		}
		List<EEPCommonActionDataBase> actionList = configEEPData.actionList;
		if (actionList == null || actionList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < actionList.Count; i++)
		{
			if (AzurWorld.CommonActionFactory.CreateAction(actionList.get_Item(i), out var action, m_CommonBlackBoard, entityGroupIndex, limitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed))
			{
				m_CommonActionList.Add(action);
			}
		}
		m_CurrentRunningIndex = -1;
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		if (m_CommonActionList == null || m_CommonActionList.Count == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		m_CurrentRunningIndex = 0;
		ICommonAction commonAction = m_CommonActionList.get_Item(m_CurrentRunningIndex);
		if (commonAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (commonAction.IsInInitializedState())
		{
			commonAction.Execute();
		}
		CheckForStatus();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (IsFinished())
		{
			return;
		}
		if (m_CommonActionList == null || m_CommonActionList.Count == 0 || m_CurrentRunningIndex < 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (m_CurrentRunningIndex >= m_CommonActionList.Count)
		{
			SetStatus(ECommonActionStatus.Success);
			return;
		}
		ICommonAction commonAction = m_CommonActionList.get_Item(m_CurrentRunningIndex);
		if (commonAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (commonAction.IsRunning())
		{
			commonAction.Update(deltaTime);
		}
		CheckForStatus();
	}

	private void CheckForStatus()
	{
		ICommonAction commonAction = m_CommonActionList.get_Item(m_CurrentRunningIndex);
		while (commonAction.IsFinished() && !CheckSubActionNeedFailOuterHelper(commonAction))
		{
			commonAction.Stop();
			m_CurrentRunningIndex++;
			if (m_CurrentRunningIndex < m_CommonActionList.Count)
			{
				commonAction = m_CommonActionList.get_Item(m_CurrentRunningIndex);
				if (commonAction == null)
				{
					SetStatus(ECommonActionStatus.Fail);
					break;
				}
				if (commonAction.IsInInitializedState())
				{
					commonAction.Execute();
				}
				continue;
			}
			SetStatus(ECommonActionStatus.Success);
			break;
		}
	}

	protected override void OnStop()
	{
		if (m_CommonActionList != null && m_CurrentRunningIndex > 0 && m_CurrentRunningIndex < m_CommonActionList.Count)
		{
			m_CommonActionList.get_Item(m_CurrentRunningIndex)?.Stop();
		}
		m_CurrentRunningIndex = -1;
		base.OnStop();
	}

	protected override void OnDispose()
	{
		if (m_CommonActionList != null)
		{
			for (int i = 0; i < m_CommonActionList.Count; i++)
			{
				AzurWorld.CommonActionFactory.Free(m_CommonActionList.get_Item(i));
			}
			AzurCollectionPool<List<ICommonAction>, ICommonAction>.Release(m_CommonActionList);
			m_CommonActionList = null;
		}
		base.OnDispose();
	}
}
