using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneRefineLockPropNetTask : NetWorkTaskBase
{
	public long m_soulInstanceId;

	public int m_lockPropId;

	public SoulStoneRefineLockPropNetTask(long p1, int p2)
	{
		m_soulInstanceId = p1;
		m_lockPropId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRedefineLockPropertyIdAck += (int p1) =>
			{
				OnSoulPropRedefineAck(p1);
			};
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRedefineLockPropertyIdAck -= OnSoulPropRedefineAck;
		}
	}

	private void OnSoulPropRedefineAck(int p1)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulRedefineLockPropertyReq(m_soulInstanceId, m_lockPropId);
	}
}
