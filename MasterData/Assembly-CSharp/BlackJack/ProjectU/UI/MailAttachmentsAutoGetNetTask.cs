using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class MailAttachmentsAutoGetNetTask : NetWorkTaskBase
{
	public List<BagItem> Reward { get; private set; }

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnMailAttachmentGetAllAck += OnMailAttachmentGetAllAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnMailAttachmentGetAllAck -= OnMailAttachmentGetAllAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendMailAttachmentGetAllReq();
	}

	private void OnMailAttachmentGetAllAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Reward = _1;
		OnTransactionComplete();
	}
}
