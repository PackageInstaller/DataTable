using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeHeadPortraitAndHeadFrameNetTask : NetWorkTaskBase
{
	private int m_headPortraitId;

	private int m_headFrameId;

	public ChangeHeadPortraitAndHeadFrameNetTask(int _1, int _1)
	{
		m_headPortraitId = _1;
		m_headFrameId = _1;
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

	protected void OnHeadPortraitAndHeadFrameSetAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
