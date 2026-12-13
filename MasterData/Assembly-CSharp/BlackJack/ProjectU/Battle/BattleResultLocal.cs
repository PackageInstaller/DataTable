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

	public void SendRetry(Action<bool> _1)
	{
		m_actionOnRetry = _1;
		if (!SendStartBattleNetTask())
		{
			NotifyRetry(_1: true);
		}
	}

	protected virtual bool SendStartBattleNetTask()
	{
		return false;
	}

	private void OnNetTaskStop(Task _1)
	{
		if (_1 is NetWorkTransactionTask netWorkTransactionTask)
		{
			if (netWorkTransactionTask.IsNetworkError)
			{
				Debug.LogError("recordTask.IsNetworkError");
				return;
			}
			OnBattleFinishNetTaskStop(_1);
			m_collection.CollectFromTaskAfterReceive(_1);
			HandleResult();
		}
	}

	protected void NotifyRetry(bool _1)
	{
		m_collection = null;
		if (m_actionOnRetry != null)
		{
			m_actionOnRetry(_1);
		}
	}

	protected virtual NetWorkTransactionTask CreateFinishNetTask()
	{
		return null;
	}

	protected void HandleRestartBattleNetTask(bool _1, int _1)
	{
		Debug.Log($"HandleRestartBattleNetTask, isNetworkError: {_1}, result: {_1}");
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			Debug.Log("BattleResultLocal Restart RandomSeed Log:  " + Singleton<BattleManager>.Instance.mainBattle._0024Ied());
		}
		if (_1)
		{
			HandleReturn();
			return;
		}
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(_1));
			if (_1 == 2005 || _1 == 5105)
			{
				BuyEnergyUITask.StartUITask();
			}
		}
		NotifyRetry(_1 == 0);
	}

	protected override void OnStartResult()
	{
		BattleResultStatInfo battleResultStatInfo = BattleStaticVar.mainBattle._0024gCd();
		m_battleStatisticsInfo = battleResultStatInfo._0024MEb();
		GameStaticVar.gamePlayer._0024PTd(battleResultStatInfo);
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
			DateTime dateTime = DateTime.Now;
			if (GameStaticVar.playerContext != null)
			{
				dateTime = GameStaticVar.playerContext.GetCurrServerTime();
			}
			string text = BattleOperateLog.OutputFightOperateLog(m_collection.battleType, sectionId, m_record, m_battleStatisticsInfo, m_battleStatisticsInfo.BattleTurnCount, canWithdrawTimes, dateTime);
			Singleton<SDKProxy>.Instance.UploadBattleLog(text);
		}
	}

	protected virtual void OnBattleFinishNetTaskStop(Task _1)
	{
	}
}
