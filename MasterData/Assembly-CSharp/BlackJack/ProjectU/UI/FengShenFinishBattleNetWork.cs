using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenFinishBattleNetWork : NetWorkTaskBase
{
	private BattleRecord m_record;

	private Action<FengShenFinishBattleNetWork> m_actionOnEnd;

	public FengShenFinalStatisticsInfo StaticInfo { get; private set; }

	public FengShenFinishBattleNetWork(BattleRecord _1)
		: base(10f, true, false)
	{
		m_record = _1;
	}

	public void Send(Action<FengShenFinishBattleNetWork> _1)
	{
		m_actionOnEnd = _1;
		Start();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameStaticVar.playerContext == null)
		{
			return false;
		}
		return flag & GameStaticVar.playerContext.SendFengShenFinishBattleReq(m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenFinishBattleAck += OnFengShenFinishBattleAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenFinishBattleAck -= OnFengShenFinishBattleAck;
		}
	}

	private void OnFengShenFinishBattleAck(int _1, FengShenFinalStatisticsInfo _1)
	{
		m_result = _1;
		StaticInfo = _1;
		OnTransactionComplete();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(this);
		}
	}
}
