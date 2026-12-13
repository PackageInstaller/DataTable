using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectHuanShouCrystalPlanClearNetTask : NetWorkTaskBase
{
	private int m_crystalPlanId;

	public SBSectHuanShouCrystalPlanClearNetTask(int _1)
	{
		m_crystalPlanId = _1;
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

	private void OnSBSectHuanShouCrystalPlanClearAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
