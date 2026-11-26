namespace Azur.Gameplay.CommonAction;

public class EEPSubGroupingParallelAction : EEPSubGroupingAction
{
	private EEPParallelStopMode m_StopMode;

	protected override void ExecuteSubGroupActions()
	{
		for (int i = 0; i < m_SubGroupActions.Count; i++)
		{
			if (m_SubGroupActions.get_Item(i) == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				break;
			}
			if (m_SubGroupActions.get_Item(i).IsInInitializedState())
			{
				m_SubGroupActions.get_Item(i).Execute();
			}
		}
	}

	protected override void UpdataSubGroupActions(float deltaTime)
	{
		for (int i = 0; i < m_SubGroupActions.Count; i++)
		{
			if (m_SubGroupActions.get_Item(i) == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				break;
			}
			if (m_SubGroupActions.get_Item(i).IsRunning())
			{
				m_SubGroupActions.get_Item(i).Update(deltaTime);
			}
		}
	}

	protected override void CheckForStatus()
	{
		switch (m_StopMode)
		{
		case EEPParallelStopMode.AllStopped:
		{
			for (int l = 0; l < m_SubGroupActions.Count; l++)
			{
				if (CheckSubActionNeedFailOuterHelper(m_SubGroupActions.get_Item(l)) || !m_SubGroupActions.get_Item(l).IsFinished())
				{
					return;
				}
			}
			SetStatus(ECommonActionStatus.Success);
			break;
		}
		case EEPParallelStopMode.AnyStopped:
		{
			for (int j = 0; j < m_SubGroupActions.Count && !CheckSubActionNeedFailOuterHelper(m_SubGroupActions.get_Item(j)); j++)
			{
				if (m_SubGroupActions.get_Item(j).IsFinished())
				{
					SetStatus(ECommonActionStatus.Success);
					break;
				}
			}
			break;
		}
		case EEPParallelStopMode.AnySuccess:
		{
			for (int k = 0; k < m_SubGroupActions.Count && !CheckSubActionNeedFailOuterHelper(m_SubGroupActions.get_Item(k)); k++)
			{
				if (m_SubGroupActions.get_Item(k).IsSucceeded())
				{
					SetStatus(ECommonActionStatus.Success);
					break;
				}
			}
			break;
		}
		case EEPParallelStopMode.AnyFailed:
		{
			for (int i = 0; i < m_SubGroupActions.Count && !CheckSubActionNeedFailOuterHelper(m_SubGroupActions.get_Item(i)); i++)
			{
				if (m_SubGroupActions.get_Item(i).IsSucceeded())
				{
					SetStatus(ECommonActionStatus.Success);
					break;
				}
			}
			break;
		}
		}
	}
}
