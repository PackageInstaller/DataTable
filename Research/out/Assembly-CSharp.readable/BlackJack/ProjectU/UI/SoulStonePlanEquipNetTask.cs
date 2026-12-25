using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStonePlanEquipNetTask : NetWorkTaskBase
{
	public int m_instanceId;

	public int m_chrId;

	public SoulStonePlanEquipNetTask(int p1, int p2)
	{
		m_instanceId = p1;
		m_chrId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulPlanApplyAck += OnSoulPlanApply;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulPlanApplyAck -= OnSoulPlanApply;
		}
	}

	private void OnSoulPlanApply(int p1)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulPlanApplyReq(m_instanceId, m_chrId);
	}
}
