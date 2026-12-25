using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneRefinePropNetTask : NetWorkTaskBase
{
	public long m_soulInstanceId;

	public bool m_bsuc;

	public SoulStoneRefinePropNetTask(long p1)
	{
		m_soulInstanceId = p1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRedefineAck += (int p1, bool p2) =>
			{
				OnSoulPropRedefineAck(p1, p2);
			};
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRedefineAck -= (int p1, bool p2) =>
			{
				OnSoulPropRedefineAck(p1, p2);
			};
		}
	}

	private void OnSoulPropRedefineAck(int p1, bool p2)
	{
		Result = p1;
		m_bsuc = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulRedefineReq(m_soulInstanceId);
	}
}
