using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class EEPRandomGroupAction : EEPEntityGroupableAction
{
	private List<ICommonAction> m_RandomGroups;

	private bool m_RerollForRepeat;

	private List<float> m_CumWeights;

	private float m_TotalWeight;

	private int m_SelectedIndex = -1;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_RandomGroups = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		EEPRandomGroupActionData configEEPData = GetConfigEEPData<EEPRandomGroupActionData>();
		TryCreateSubActions(configEEPData);
	}

	private void TryCreateSubActions(EEPRandomGroupActionData actionData)
	{
		if (actionData == null)
		{
			return;
		}
		m_RerollForRepeat = actionData.selectData.rerollForRepeat;
		actionData.selectData.ComputeCumWeights(out m_CumWeights, out m_TotalWeight);
		List<EEPRandomSelectEntryData<EEPSubActionData>> entryList = actionData.selectData.entryList;
		if (m_RerollForRepeat)
		{
			for (int i = 0; i < entryList.Count; i++)
			{
				AzurWorld.CommonActionFactory.CreateAction(entryList.get_Item(i).value?.PackageSubActionData(), out var action, m_CommonBlackBoard, entityGroupIndex, limitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
				m_RandomGroups.Add(action);
			}
			return;
		}
		m_SelectedIndex = RandomSelectIndex(actionData);
		if (m_SelectedIndex >= 0)
		{
			AzurWorld.CommonActionFactory.CreateAction(entryList.get_Item(m_SelectedIndex).value?.PackageSubActionData(), out var action2, m_CommonBlackBoard, entityGroupIndex, limitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
			if (action2 != null)
			{
				m_RandomGroups.Add(action2);
				m_SelectedIndex = 0;
			}
			else
			{
				m_SelectedIndex = -1;
			}
		}
	}

	private int RandomSelectIndex(EEPRandomGroupActionData configData)
	{
		return RandomHelper.RandomIndexWithCumWeights(m_CumWeights, m_TotalWeight);
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		if (m_RandomGroups == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		if (m_RerollForRepeat)
		{
			EEPRandomGroupActionData configEEPData = GetConfigEEPData<EEPRandomGroupActionData>();
			m_SelectedIndex = RandomSelectIndex(configEEPData);
		}
		if (m_RandomGroups == null || m_RandomGroups.Count <= m_SelectedIndex || m_SelectedIndex < 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		ExecuteSelected();
		CheckForStatus();
	}

	private void ExecuteSelected()
	{
		ICommonAction commonAction = m_RandomGroups.get_Item(m_SelectedIndex);
		if (commonAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else if (commonAction.IsInInitializedState())
		{
			commonAction.Execute();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!IsFinished())
		{
			if (m_RandomGroups == null || m_RandomGroups.Count <= m_SelectedIndex || m_SelectedIndex < 0)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			UpdateSelected(deltaTime);
			CheckForStatus();
		}
	}

	private void UpdateSelected(float deltaTime)
	{
		ICommonAction commonAction = m_RandomGroups.get_Item(m_SelectedIndex);
		if (commonAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else if (commonAction.IsRunning())
		{
			commonAction.Update(deltaTime);
		}
	}

	private void CheckForStatus()
	{
		ICommonAction commonAction = m_RandomGroups.get_Item(m_SelectedIndex);
		if (!CheckSubActionNeedFailOuterHelper(commonAction) && commonAction.IsFinished())
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnStop()
	{
		if (m_RandomGroups != null)
		{
			for (int i = 0; i < m_RandomGroups.Count; i++)
			{
				m_RandomGroups.get_Item(i).Stop();
			}
		}
		base.OnStop();
	}

	protected override void OnDispose()
	{
		if (m_RandomGroups != null)
		{
			for (int i = 0; i < m_RandomGroups.Count; i++)
			{
				AzurWorld.CommonActionFactory.Free(m_RandomGroups.get_Item(i));
			}
			AzurCollectionPool<List<ICommonAction>, ICommonAction>.Release(m_RandomGroups);
			m_RandomGroups = null;
		}
		if (m_CumWeights != null)
		{
			AzurCollectionPool<List<float>, float>.Release(m_CumWeights);
			m_CumWeights = null;
		}
		base.OnDispose();
	}
}
