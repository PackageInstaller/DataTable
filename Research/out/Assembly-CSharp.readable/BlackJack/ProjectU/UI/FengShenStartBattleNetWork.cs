using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenStartBattleNetWork : NetWorkTaskBase
{
	private Action<FengShenStartBattleNetWork> m_actionOnEnd;

	public FengShenStartBattleNetWork()
		: base(10f, p2: true, p3: false)
	{
	}

	public void Send(Action<FengShenStartBattleNetWork> p1)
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
		return flag & GameStaticVar.playerContext.SendFengShenStartBattleReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenStartBattleAck += OnFengShenStartBattleAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenStartBattleAck -= OnFengShenStartBattleAck;
		}
	}

	private void OnFengShenStartBattleAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(this);
		}
	}
}
