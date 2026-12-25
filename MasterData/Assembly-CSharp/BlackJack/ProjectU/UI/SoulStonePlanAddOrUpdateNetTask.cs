using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStonePlanAddOrUpdateNetTask : NetWorkTaskBase
{
	public SoulPlanInfo m_plan;

	public SoulStonePlanAddOrUpdateNetTask(SoulPlanInfo p1)
	{
		m_plan = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulPlanUpdateAck += OnSoulPlanUpdate;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulPlanUpdateAck -= OnSoulPlanUpdate;
		}
	}

	private void OnSoulPlanUpdate(int p1, SoulPlanInfo p2)
	{
		Result = p1;
		m_plan = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulPlanUpdateReq(m_plan);
	}
}
