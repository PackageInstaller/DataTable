using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class EEPParallelGroupAction : EEPEntityGroupableAction
{
	private EEPParallelStopMode m_StopMode;

	private List<ICommonAction> m_ParallelGroups;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_ParallelGroups = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		EEPParallelGroupActionData configEEPData = GetConfigEEPData<EEPParallelGroupActionData>();
		TryCreateSubActions(configEEPData);
	}

	private void TryCreateSubActions(EEPParallelGroupActionData actionData)
	{
		if (actionData == null)
		{
			return;
		}
		List<EEPSubActionData> parallelGroups = actionData.parallelGroups;
		if (parallelGroups == null || parallelGroups.Count == 0)
		{
			return;
		}
		m_StopMode = actionData.stopMode;
		for (int i = 0; i < parallelGroups.Count; i++)
		{
			AzurWorld.CommonActionFactory.CreateAction(parallelGroups.get_Item(i)?.PackageSubActionData(), out var action, m_CommonBlackBoard, entityGroupIndex, limitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
			if (action != null)
			{
				m_ParallelGroups.Add(action);
			}
		}
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		if (m_ParallelGroups == null || m_ParallelGroups.Count == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		ExecuteAllGroups();
		CheckForStatus();
	}

	private void ExecuteAllGroups()
	{
		for (int i = 0; i < m_ParallelGroups.Count; i++)
		{
			if (m_ParallelGroups.get_Item(i) == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				break;
			}
			if (m_ParallelGroups.get_Item(i).IsInInitializedState())
			{
				m_ParallelGroups.get_Item(i).Execute();
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!IsFinished())
		{
			if (m_ParallelGroups == null || m_ParallelGroups.Count == 0)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			UpdateAllGroups(deltaTime);
			CheckForStatus();
		}
	}

	private void UpdateAllGroups(float deltaTime)
	{
		for (int i = 0; i < m_ParallelGroups.Count; i++)
		{
			if (m_ParallelGroups.get_Item(i) == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				break;
			}
			if (m_ParallelGroups.get_Item(i).IsRunning())
			{
				m_ParallelGroups.get_Item(i).Update(deltaTime);
			}
		}
	}

	private void CheckForStatus()
	{
		switch (m_StopMode)
		{
		case EEPParallelStopMode.AllStopped:
		{
			for (int l = 0; l < m_ParallelGroups.Count; l++)
			{
				if (CheckSubActionNeedFailOuterHelper(m_ParallelGroups.get_Item(l)) || !m_ParallelGroups.get_Item(l).IsFinished())
				{
					return;
				}
			}
			SetStatus(ECommonActionStatus.Success);
			break;
		}
		case EEPParallelStopMode.AnyStopped:
		{
			for (int j = 0; j < m_ParallelGroups.Count && !CheckSubActionNeedFailOuterHelper(m_ParallelGroups.get_Item(j)); j++)
			{
				if (m_ParallelGroups.get_Item(j).IsFinished())
				{
					SetStatus(ECommonActionStatus.Success);
					break;
				}
			}
			break;
		}
		case EEPParallelStopMode.AnySuccess:
		{
			for (int k = 0; k < m_ParallelGroups.Count && !CheckSubActionNeedFailOuterHelper(m_ParallelGroups.get_Item(k)); k++)
			{
				if (m_ParallelGroups.get_Item(k).IsSucceeded())
				{
					SetStatus(ECommonActionStatus.Success);
					break;
				}
			}
			break;
		}
		case EEPParallelStopMode.AnyFailed:
		{
			for (int i = 0; i < m_ParallelGroups.Count && !CheckSubActionNeedFailOuterHelper(m_ParallelGroups.get_Item(i)); i++)
			{
				if (m_ParallelGroups.get_Item(i).IsSucceeded())
				{
					SetStatus(ECommonActionStatus.Success);
					break;
				}
			}
			break;
		}
		}
	}

	protected override void OnStop()
	{
		if (m_ParallelGroups != null)
		{
			for (int i = 0; i < m_ParallelGroups.Count; i++)
			{
				m_ParallelGroups.get_Item(i)?.Stop();
			}
		}
		base.OnStop();
	}

	protected override void OnDispose()
	{
		if (m_ParallelGroups != null)
		{
			for (int i = 0; i < m_ParallelGroups.Count; i++)
			{
				if (m_ParallelGroups.get_Item(i) != null)
				{
					AzurWorld.CommonActionFactory.Free(m_ParallelGroups.get_Item(i));
				}
			}
			AzurCollectionPool<List<ICommonAction>, ICommonAction>.Release(m_ParallelGroups);
			m_ParallelGroups = null;
		}
		base.OnDispose();
	}
}
