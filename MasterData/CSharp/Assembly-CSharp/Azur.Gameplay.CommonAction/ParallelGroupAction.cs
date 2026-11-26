using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class ParallelGroupAction : BaseCommonAction
{
	private List<ICommonAction> m_CommonActionList;

	protected override void OnCreate()
	{
		m_CommonActionList = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		CreateAction();
	}

	private bool CreateAction()
	{
		ParallelGroupActionData parallelGroupActionData = GetConfigData<ParallelGroupActionData>();
		if (parallelGroupActionData == null)
		{
			return false;
		}
		List<CommonActionDataBase> stpActionList = parallelGroupActionData.stpActionList;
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
		ExecuteAllActions();
		SetStatus(ECommonActionStatus.Running);
	}

	private void ExecuteAllActions()
	{
		for (int i = 0; i < m_CommonActionList.Count; i++)
		{
			m_CommonActionList.get_Item(i).Execute();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (GetStatus() != ECommonActionStatus.Success && m_CommonActionList != null)
		{
			UpdateAllActions(deltaTime);
			if (!CheckIsRunning())
			{
				SetStatus(ECommonActionStatus.Success);
			}
		}
	}

	private bool CheckIsRunning()
	{
		if (m_CommonActionList == null)
		{
			return false;
		}
		for (int i = 0; i < m_CommonActionList.Count; i++)
		{
			if (m_CommonActionList.get_Item(i).GetStatus() == ECommonActionStatus.Running)
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateAllActions(float deltaTime)
	{
		if (m_CommonActionList == null)
		{
			return;
		}
		for (int i = 0; i < m_CommonActionList.Count; i++)
		{
			if (m_CommonActionList.get_Item(i).GetStatus() == ECommonActionStatus.Running)
			{
				m_CommonActionList.get_Item(i).Update(deltaTime);
			}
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
	}
}
