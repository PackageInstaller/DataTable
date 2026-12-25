using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class MailAttachmentsGetNetTask : NetWorkTaskBase
{
	private ulong m_instanceID;

	public List<BagItem> Reward { get; private set; }

	public MailAttachmentsGetNetTask(ulong p1)
	{
		m_instanceID = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnMailAttachmentsGetAck += OnMailAttachmentsGetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnMailAttachmentsGetAck -= OnMailAttachmentsGetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendMailAttachmentsGetReq(m_instanceID);
	}

	private void OnMailAttachmentsGetAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Reward = p2;
		OnTransactionComplete();
	}
}
