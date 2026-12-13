using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneRefinePropNetTask : NetWorkTaskBase
{
	public long m_soulInstanceId;

	public bool m_bsuc;

	public SoulStoneRefinePropNetTask(long _1)
	{
		m_soulInstanceId = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRedefineAck += (int num, bool flag) =>
			{
				OnSoulPropRedefineAck(num, flag);
			};
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRedefineAck -= (int num, bool flag) =>
			{
				OnSoulPropRedefineAck(num, flag);
			};
		}
	}

	private void OnSoulPropRedefineAck(int _1, bool _1)
	{
		Result = _1;
		m_bsuc = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulRedefineReq(m_soulInstanceId);
	}
}
