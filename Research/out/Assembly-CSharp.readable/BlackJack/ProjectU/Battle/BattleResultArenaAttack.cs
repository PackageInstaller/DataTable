using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultArenaAttack : BattleResultLocal
{
	protected bool m_isReceiveNotify;

	protected bool m_isStartResult;

	protected override int sectionId => 0;

	protected override bool needSendNetTaskOnLose => true;

	protected override bool needSendNetTaskOnFormation => true;

	protected override bool needShowResult => true;

	protected override bool canRetry => false;

	protected virtual bool canStartHandleResult
	{
		get
		{
			if (m_isReceiveNotify && m_isStartResult)
			{
				return !m_hasHandledResult;
			}
			return false;
		}
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new ArenaBattleFinishedNetTask(m_record);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("ArenaPanelType", ArenaPanelType.ArenaMain);
	}

	public void ReceiveArenaBattleReportNtf()
	{
		m_isReceiveNotify = true;
		TryStartHandleResult();
	}

	protected override void HandleResult()
	{
		m_isStartResult = true;
		if (m_collection.result != 0)
		{
			m_isReceiveNotify = true;
		}
		TryStartHandleResult();
	}

	protected virtual void OnStartHandleResult()
	{
		base.HandleResult();
	}

	protected virtual void TryStartHandleResult()
	{
		if (canStartHandleResult)
		{
			OnStartHandleResult();
		}
		else
		{
			LogOutWaiting();
		}
	}

	protected virtual void LogOutWaiting()
	{
		Debug.LogError("[Result]m_isReceiveNotify:" + m_isReceiveNotify);
		Debug.LogError("[Result]m_isStartResult:" + m_isStartResult);
	}
}
