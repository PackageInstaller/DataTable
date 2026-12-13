using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStonePlanEquipNetTask : NetWorkTaskBase
{
	public int m_instanceId;

	public int m_chrId;

	public SoulStonePlanEquipNetTask(int _1, int _1)
	{
		m_instanceId = _1;
		m_chrId = _1;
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

	private void OnSoulPlanApply(int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulPlanApplyReq(m_instanceId, m_chrId);
	}
}
