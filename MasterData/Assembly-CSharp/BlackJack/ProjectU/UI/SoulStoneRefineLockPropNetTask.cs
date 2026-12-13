using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneRefineLockPropNetTask : NetWorkTaskBase
{
	public long m_soulInstanceId;

	public int m_lockPropId;

	public SoulStoneRefineLockPropNetTask(long _1, int _1)
	{
		m_soulInstanceId = _1;
		m_lockPropId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRedefineLockPropertyIdAck += (int num) =>
			{
				OnSoulPropRedefineAck(num);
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

	private void OnSoulPropRedefineAck(int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulRedefineLockPropertyReq(m_soulInstanceId, m_lockPropId);
	}
}
