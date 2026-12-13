using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectFaBaoNetTask : NetWorkTaskBase<FengShenSelectFaBaoNetTask>
{
	private List<int> m_selectedFaBaoList;

	public FengShenSelectFaBaoNetTask(List<int> _1)
	{
		m_selectedFaBaoList = _1;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendFengShenSelectFaBaoReq(m_selectedFaBaoList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenSelectFaBaoAck += OnFengShenSelectFaBao;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenSelectFaBaoAck -= OnFengShenSelectFaBao;
		}
	}

	private void OnFengShenSelectFaBao(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
