using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenStartBattleNetWork : NetWorkTaskBase
{
	private Action<FengShenStartBattleNetWork> m_actionOnEnd;

	public FengShenStartBattleNetWork()
		: base(10f, true, false)
	{
	}

	public void Send(Action<FengShenStartBattleNetWork> _1)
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

	private void OnFengShenStartBattleAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(this);
		}
	}
}
