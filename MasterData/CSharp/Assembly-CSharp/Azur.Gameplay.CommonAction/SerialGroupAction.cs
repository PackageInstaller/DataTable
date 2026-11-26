using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class SerialGroupAction : BaseCommonAction
{
	private int m_CurrentRunningIndex;

	private List<ICommonAction> m_CommonActionList;

	protected override void OnCreate()
	{
		m_CommonActionList = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		CreateAction();
	}

	private bool CreateAction()
	{
		SerialGroupActionData serialGroupActionData = GetConfigData<SerialGroupActionData>();
		if (serialGroupActionData == null)
		{
			return false;
		}
		List<CommonActionDataBase> stpActionList = serialGroupActionData.stpActionList;
		if (stpActionList == null)
		{
			return false;
		}
		for (int i = 0; i < stpActionList.Count; i++)
		{
			if (AzurWorld.CommonActionFactory.CreateAction(stpActionList.get_Item(i), out var action, m_CommonBlackBoard))
			{
				m_CommonActionList.Add(action);
			}
		}
		m_CurrentRunningIndex = 0;
		return true;
	}

	protected override void OnPreload()
	{
		if (m_CommonActionList != null && m_CommonActionList.Count != 0)
		{
			for (int i = 0; i < m_CommonActionList.Count; i++)
			{
				m_CommonActionList.get_Item(i).Preload();
			}
		}
	}

	protected override void OnExecute()
	{
		if (m_CommonActionList == null || m_CommonActionList.Count == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_CurrentRunningIndex = 0;
		ExecuteCurrentAction();
	}

	private void ExecuteCurrentAction()
	{
		if (m_CommonActionList != null)
		{
			if (m_CurrentRunningIndex < m_CommonActionList.Count)
			{
				m_CommonActionList.get_Item(m_CurrentRunningIndex).Execute();
				SetStatus(ECommonActionStatus.Running);
			}
			else
			{
				SetStatus(ECommonActionStatus.Success);
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (IsFinished() || m_CommonActionList == null || m_CurrentRunningIndex >= m_CommonActionList.Count)
		{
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
		while (commonAction.IsFinished())
		{
			commonAction.Stop();
			m_CurrentRunningIndex++;
			if (m_CurrentRunningIndex < m_CommonActionList.Count)
			{
				commonAction = m_CommonActionList.get_Item(m_CurrentRunningIndex);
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
		if (m_CommonActionList != null)
		{
			for (int i = 0; i < m_CommonActionList.Count; i++)
			{
				m_CommonActionList.get_Item(i).Stop();
				ClassManager.Free(m_CommonActionList.get_Item(i));
			}
			m_CommonActionList.Clear();
			AzurCollectionPool<List<ICommonAction>, ICommonAction>.Release(m_CommonActionList);
			m_CommonActionList = null;
		}
		m_CurrentRunningIndex = 0;
	}
}
