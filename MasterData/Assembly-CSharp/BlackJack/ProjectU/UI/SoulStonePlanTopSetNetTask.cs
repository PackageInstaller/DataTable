using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStonePlanTopSetNetTask : NetWorkTaskBase
{
	public int m_instanceId;

	public bool m_bTop;

	public SoulStonePlanTopSetNetTask(int _1, bool _1)
	{
		m_instanceId = _1;
		m_bTop = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulPlanSetTopStateAck += OnSoulPlanRemove;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulPlanSetTopStateAck -= OnSoulPlanRemove;
		}
	}

	private void OnSoulPlanRemove(int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulPlanSetTopStateReq(m_instanceId, m_bTop);
	}
}
