using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectHuanShouCrystalPlanClearNetTask : NetWorkTaskBase
{
	private int m_crystalPlanId;

	public SBSectHuanShouCrystalPlanClearNetTask(int p1)
	{
		m_crystalPlanId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouCrystalPlanClearAck += OnSBSectHuanShouCrystalPlanClearAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouCrystalPlanClearAck -= OnSBSectHuanShouCrystalPlanClearAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouCrystalPlanClearReq(m_crystalPlanId);
	}

	private void OnSBSectHuanShouCrystalPlanClearAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
