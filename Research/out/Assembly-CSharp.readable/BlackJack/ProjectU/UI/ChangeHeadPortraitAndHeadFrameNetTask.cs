using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeHeadPortraitAndHeadFrameNetTask : NetWorkTaskBase
{
	private int m_headPortraitId;

	private int m_headFrameId;

	public ChangeHeadPortraitAndHeadFrameNetTask(int p1, int p2)
	{
		m_headPortraitId = p1;
		m_headFrameId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnHeadIconSetAck += OnHeadPortraitAndHeadFrameSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHeadIconSetAck -= OnHeadPortraitAndHeadFrameSetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHeadIconSetReq(m_headPortraitId, m_headFrameId);
	}

	protected void OnHeadPortraitAndHeadFrameSetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
