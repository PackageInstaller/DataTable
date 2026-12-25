using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenFinishBattleNetWork : NetWorkTaskBase
{
	private BattleRecord m_record;

	private Action<FengShenFinishBattleNetWork> m_actionOnEnd;

	public FengShenFinalStatisticsInfo StaticInfo { get; private set; }

	public FengShenFinishBattleNetWork(BattleRecord p1)
		: base(10f, p2: true, p3: false)
	{
		m_record = p1;
	}

	public void Send(Action<FengShenFinishBattleNetWork> p1)
	{
		m_actionOnEnd = p1;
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

	private void OnFengShenFinishBattleAck(int p1, FengShenFinalStatisticsInfo p2)
	{
		m_result = p1;
		StaticInfo = p2;
		OnTransactionComplete();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(this);
		}
	}
}
