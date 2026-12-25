using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public abstract class BattleResultLocal : BattleResultBase
{
	protected BattleStatisticsInfo m_battleStatisticsInfo;

	protected abstract int sectionId { get; }

	protected virtual bool needSendNetTaskOnLose => false;

	protected virtual bool needSendNetTaskOnFormation => false;

	protected override bool canRetry => true;

	public void SendRetry(Action<bool> p1)
	{
		m_actionOnRetry = p1;
		if (!SendStartBattleNetTask())
		{
			NotifyRetry(p1: true);
		}
	}

	protected virtual bool SendStartBattleNetTask()
	{
		return false;
	}

	private void OnNetTaskStop(Task p1)
	{
		if (p1 is NetWorkTransactionTask netWorkTransactionTask)
		{
			if (netWorkTransactionTask.IsNetworkError)
			{
				Debug.LogError("recordTask.IsNetworkError");
				return;
			}
			OnBattleFinishNetTaskStop(p1);
			m_collection.CollectFromTaskAfterReceive(p1);
			HandleResult();
		}
	}

	protected void NotifyRetry(bool p1)
	{
		m_collection = null;
		if (m_actionOnRetry != null)
		{
			m_actionOnRetry(p1);
		}
	}

	protected virtual NetWorkTransactionTask CreateFinishNetTask()
	{
		return null;
	}

	protected void HandleRestartBattleNetTask(bool p1, int p2)
	{
		Debug.Log($"HandleRestartBattleNetTask, isNetworkError: {p1}, result: {p2}");
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			Debug.Log("BattleResultLocal Restart RandomSeed Log:  " + Singleton<BattleManager>.Instance.mainBattle._0024Kfd());
		}
		if (p1)
		{
			HandleReturn();
			return;
		}
		if (p2 != 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(p2));
			if (p2 == 2005 || p2 == 5105)
			{
				BuyEnergyUITask.StartUITask();
			}
		}
		NotifyRetry(p2 == 0);
	}

	protected override void OnStartResult()
	{
		BattleResultStatInfo battleResultStatInfo = BattleStaticVar.mainBattle._0024iDd();
		m_battleStatisticsInfo = battleResultStatInfo._0024Sfb();
		GameStaticVar.gamePlayer._0024RUd(battleResultStatInfo);
		bool flag = m_collection.isWin || (needSendNetTaskOnLose && ((m_collection.record != null && m_collection.record.m_battleState != 4) || (needSendNetTaskOnFormation ? true : false)));
		NetWorkTransactionTask netWorkTransactionTask = CreateFinishNetTask();
		if (netWorkTransactionTask != null)
		{
			if (flag)
			{
				netWorkTransactionTask.SetAutoRetry();
				netWorkTransactionTask.EventOnStop += OnNetTaskStop;
				netWorkTransactionTask.Start();
			}
			else
			{
				SendCancel();
			}
		}
		else
		{
			HandleResult();
		}
	}

	private void SendCancel()
	{
		ArenaBattleCancelNetTask arenaBattleCancelNetTask = new ArenaBattleCancelNetTask();
		arenaBattleCancelNetTask.SetAutoRetry();
		arenaBattleCancelNetTask.EventOnStop += OnNetTaskStop;
		arenaBattleCancelNetTask.Start();
		if (m_collection != null && m_collection.battleType != BattleType.BattleType_None && m_record != null && m_battleStatisticsInfo != null)
		{
			string canWithdrawTimes = Singleton<WithdrawLocalHandler>.Instance.GetCanWithdrawTimes();
			DateTime p = DateTime.Now;
			if (GameStaticVar.playerContext != null)
			{
				p = GameStaticVar.playerContext.GetCurrServerTime();
			}
			string p2 = BattleOperateLog.OutputFightOperateLog(m_collection.battleType, sectionId, m_record, m_battleStatisticsInfo, m_battleStatisticsInfo.BattleTurnCount, canWithdrawTimes, p);
			Singleton<SDKProxy>.Instance.UploadBattleLog(p2);
		}
	}

	protected virtual void OnBattleFinishNetTaskStop(Task p1)
	{
	}
}
