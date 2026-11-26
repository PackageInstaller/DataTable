namespace Azur.Gameplay.CommonAction;

public class EEPSubGroupingSerialAction : EEPSubGroupingAction
{
	private int m_CurrentRunningIndex = -1;

	protected override void ExecuteSubGroupActions()
	{
		m_CurrentRunningIndex = 0;
		ICommonAction commonAction = m_SubGroupActions.get_Item(m_CurrentRunningIndex);
		if (commonAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else if (commonAction.IsInInitializedState())
		{
			commonAction.Execute();
		}
	}

	protected override void UpdataSubGroupActions(float deltaTime)
	{
		if (m_CurrentRunningIndex < 0 || m_CurrentRunningIndex >= m_SubGroupActions.Count)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		ICommonAction commonAction = m_SubGroupActions.get_Item(m_CurrentRunningIndex);
		if (commonAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else if (commonAction.IsRunning())
		{
			commonAction.Update(deltaTime);
		}
	}

	protected override void CheckForStatus()
	{
		ICommonAction commonAction = m_SubGroupActions.get_Item(m_CurrentRunningIndex);
		while (commonAction.IsFinished() && !CheckSubActionNeedFailOuterHelper(commonAction))
		{
			commonAction.Stop();
			m_CurrentRunningIndex++;
			if (m_CurrentRunningIndex < m_SubGroupActions.Count)
			{
				commonAction = m_SubGroupActions.get_Item(m_CurrentRunningIndex);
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
		if (m_SubGroupActions != null && m_CurrentRunningIndex >= 0 && m_CurrentRunningIndex < m_SubGroupActions.Count)
		{
			m_SubGroupActions.get_Item(m_CurrentRunningIndex)?.Stop();
		}
		m_CurrentRunningIndex = -1;
		base.OnStop();
	}
}
