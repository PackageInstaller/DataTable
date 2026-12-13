using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStonePlanAddOrUpdateNetTask : NetWorkTaskBase
{
	public SoulPlanInfo m_plan;

	public SoulStonePlanAddOrUpdateNetTask(SoulPlanInfo _1)
	{
		m_plan = _1;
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

	private void OnSoulPlanUpdate(int _1, SoulPlanInfo _1)
	{
		Result = _1;
		m_plan = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulPlanUpdateReq(m_plan);
	}
}
