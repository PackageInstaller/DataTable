using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public abstract class EEPSubGroupingAction : EEPCommonActionBase, IEEPCommonActionEntityGroupable, IEEPCommonActionSubGroupable
{
	protected int m_TotalNum;

	protected List<ICommonAction> m_SubGroupActions;

	public int entityGroupIndex { get; set; } = -1;

	public List<int> limitedIndicesInGroup { get; set; }

	public int wholeGroupSize { get; set; } = -1;

	public int wholeGroupRandomSeed { get; set; } = -1;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_SubGroupActions = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		EEPSubGroupingActionData configEEPData = GetConfigEEPData<EEPSubGroupingActionData>();
		TryCreateSubActions(configEEPData);
	}

	private void TryCreateSubActions(EEPSubGroupingActionData actionData)
	{
		if (actionData == null || limitedIndicesInGroup == null)
		{
			return;
		}
		List<List<int>> list = AzurCollectionPool<List<List<int>>, List<int>>.Get();
		ComputeInSubGroupsIndexLists(actionData, list);
		int count = list.Count;
		if (actionData.subGroupsUseDifferentActions)
		{
			int count2 = actionData.subGroupActions.Count;
			if (actionData.nonDefaultSubGroupActionMapping)
			{
				for (int i = 0; i < actionData.subGroupActionMappingList.Count; i++)
				{
					List<WorldConst.EEEPSubGroup> subGroupIndices = actionData.subGroupActionMappingList.get_Item(i).subGroupIndices;
					for (int j = 0; j < subGroupIndices.Count; j++)
					{
						List<int> inLimitedIndicesInGroup = list.get_Item(j % count);
						EEPSubActionData eEPSubActionData = actionData.subGroupActions.get_Item(i);
						AzurWorld.CommonActionFactory.CreateAction(eEPSubActionData?.PackageSubActionData(), out var action, m_CommonBlackBoard, entityGroupIndex, inLimitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
						if (action != null)
						{
							m_SubGroupActions.Add(action);
						}
					}
				}
			}
			else
			{
				for (int k = 0; k < count; k++)
				{
					List<int> inLimitedIndicesInGroup2 = list.get_Item(k);
					EEPSubActionData eEPSubActionData2 = actionData.subGroupActions.get_Item(k % count2);
					AzurWorld.CommonActionFactory.CreateAction(eEPSubActionData2?.PackageSubActionData(), out var action2, m_CommonBlackBoard, entityGroupIndex, inLimitedIndicesInGroup2, wholeGroupSize, wholeGroupRandomSeed);
					if (action2 != null)
					{
						m_SubGroupActions.Add(action2);
					}
				}
			}
		}
		else
		{
			for (int l = 0; l < count; l++)
			{
				List<int> inLimitedIndicesInGroup3 = list.get_Item(l);
				EEPSubActionData subGroupAction = actionData.subGroupAction;
				AzurWorld.CommonActionFactory.CreateAction(subGroupAction?.PackageSubActionData(), out var action3, m_CommonBlackBoard, entityGroupIndex, inLimitedIndicesInGroup3, wholeGroupSize, wholeGroupRandomSeed);
				if (action3 != null)
				{
					m_SubGroupActions.Add(action3);
				}
			}
		}
		foreach (List<int> item in list)
		{
			AzurCollectionPool<List<int>, int>.Release(item);
		}
		AzurCollectionPool<List<List<int>>, List<int>>.Release(list);
	}

	private void ComputeInSubGroupsIndexLists(EEPSubGroupingActionData configData, List<List<int>> subGroupsIndexLists)
	{
		subGroupsIndexLists.Clear();
		int count = limitedIndicesInGroup.Count;
		switch (configData.subGroupingMethod)
		{
		case EEEPSubGroupingMethod.Individuals:
		{
			for (int j = 0; j < count; j++)
			{
				List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
				list2.Add(j);
				subGroupsIndexLists.Add(list2);
			}
			break;
		}
		case EEEPSubGroupingMethod.FixSizedSubGroups:
		{
			int i = 0;
			List<int> list = null;
			for (; i < count; i++)
			{
				if (i % configData.paramX == 0)
				{
					if (list != null)
					{
						subGroupsIndexLists.Add(list);
					}
					list = AzurCollectionPool<List<int>, int>.Get();
				}
				list.Add(i);
			}
			if (list != null)
			{
				subGroupsIndexLists.Add(list);
			}
			break;
		}
		case EEEPSubGroupingMethod.FixNumedSubGroups:
		case EEEPSubGroupingMethod.Custom:
			break;
		}
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		if (m_SubGroupActions == null || m_SubGroupActions.Count == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		ExecuteSubGroupActions();
		CheckForStatus();
	}

	protected abstract void ExecuteSubGroupActions();

	protected override void OnUpdate(float deltaTime)
	{
		if (!IsFinished())
		{
			if (m_SubGroupActions == null || m_SubGroupActions.Count == 0)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			UpdataSubGroupActions(deltaTime);
			CheckForStatus();
		}
	}

	protected abstract void UpdataSubGroupActions(float deltaTime);

	protected abstract void CheckForStatus();

	protected override void OnStop()
	{
		if (m_SubGroupActions != null)
		{
			for (int i = 0; i < m_SubGroupActions.Count; i++)
			{
				m_SubGroupActions.get_Item(i)?.Stop();
			}
		}
		base.OnStop();
	}

	protected override void OnDispose()
	{
		if (m_SubGroupActions != null)
		{
			for (int i = 0; i < m_SubGroupActions.Count; i++)
			{
				if (m_SubGroupActions.get_Item(i) != null)
				{
					AzurWorld.CommonActionFactory.Free(m_SubGroupActions.get_Item(i));
				}
			}
			AzurCollectionPool<List<ICommonAction>, ICommonAction>.Release(m_SubGroupActions);
			m_SubGroupActions = null;
		}
		base.OnDispose();
	}
}
