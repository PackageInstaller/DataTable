using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BusinessCardGetNetTask : NetWorkTaskBase
{
	private string m_userID;

	public BusinessCard BusinessCard { get; set; }

	public BusinessCardGetNetTask(string _1)
	{
		m_userID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBusinessCardSelectAck += OnBusinessCardGetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBusinessCardSelectAck -= OnBusinessCardGetAck;
		}
	}

	protected void OnBusinessCardGetAck(int _1, BusinessCard _1)
	{
		Result = _1;
		BusinessCard = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBusinessCardSelectReq(m_userID);
	}
}
