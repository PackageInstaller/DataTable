using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class EEPRepeatGroupAction : EEPEntityGroupableAction
{
	private bool m_IsInfinite;

	private int m_RepeatTimes = 1;

	private int m_CurrentRepeatedTimes;

	private ICommonAction m_SubAction;

	protected override void OnCreate()
	{
		base.OnCreate();
		EEPRepeatGroupActionData configEEPData = GetConfigEEPData<EEPRepeatGroupActionData>();
		TryCreateSubActions(configEEPData);
	}

	private void TryCreateSubActions(EEPRepeatGroupActionData actionData)
	{
		if (actionData != null)
		{
			EEPSubActionData repeatGroup = actionData.repeatGroup;
			AzurWorld.CommonActionFactory.CreateAction(repeatGroup?.PackageSubActionData(), out m_SubAction, m_CommonBlackBoard, entityGroupIndex, limitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
		}
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		if (m_SubAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		EEPRepeatGroupActionData configEEPData = GetConfigEEPData<EEPRepeatGroupActionData>();
		m_IsInfinite = configEEPData.timesData.IsInfinite();
		if (!m_IsInfinite)
		{
			m_RepeatTimes = configEEPData.timesData.GetRepeatTimes();
			if (m_RepeatTimes <= 0)
			{
				SetStatus(ECommonActionStatus.Success);
				return;
			}
		}
		SetStatus(ECommonActionStatus.Running);
		m_CurrentRepeatedTimes = 0;
		ExecuteSubAction();
		CheckForStatus();
	}

	private void ExecuteSubAction()
	{
		if (m_SubAction.IsInInitializedState())
		{
			m_SubAction.Execute();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!IsFinished())
		{
			if (m_SubAction == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			UpdateSubAction(deltaTime);
			CheckForStatus();
		}
	}

	private void UpdateSubAction(float deltaTime)
	{
		if (m_SubAction.IsRunning())
		{
			m_SubAction.Update(deltaTime);
		}
	}

	private void CheckForStatus()
	{
		while (m_SubAction.IsFinished() && !CheckSubActionNeedFailOuterHelper(m_SubAction))
		{
			m_SubAction.Stop();
			m_CurrentRepeatedTimes++;
			if (m_IsInfinite || m_CurrentRepeatedTimes < m_RepeatTimes)
			{
				m_SubAction.Execute();
				continue;
			}
			SetStatus(ECommonActionStatus.Success);
			break;
		}
	}

	protected override void OnStop()
	{
		if (m_SubAction != null)
		{
			m_SubAction.Stop();
		}
		base.OnStop();
	}

	protected override void OnDispose()
	{
		if (m_SubAction != null)
		{
			AzurWorld.CommonActionFactory.Free(m_SubAction);
			m_SubAction = null;
		}
		base.OnDispose();
	}
}
