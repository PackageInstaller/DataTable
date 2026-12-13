using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoExchangeNetTask : NetWorkTaskBase
{
	public Dictionary<int, int> m_faBaoDic;

	public FaBaoExchangeNetTask(Dictionary<int, int> _1)
	{
		m_faBaoDic = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFaBaoLinBaoFragmentAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoLinBaoFragmentAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, Dictionary<int, int> _1)
	{
		Result = _1;
		m_faBaoDic = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFaBaoLinbaoFragmentExchangeReq(m_faBaoDic);
	}
}
