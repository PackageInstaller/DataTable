using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectHuanShouCrystalPlanChangePlateNetTask : NetWorkTaskBase
{
	private int m_crystalPlanId;

	private int m_plateId;

	public SBSectHuanShouCrystalPlanChangePlateNetTask(int _1, int _1)
	{
		m_crystalPlanId = _1;
		m_plateId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouCrystalPlanChangePlateAck += OnSBSectHuanShouCrystalPlanChangePlateAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouCrystalPlanChangePlateAck -= OnSBSectHuanShouCrystalPlanChangePlateAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouCrystalPlanChangePlateReq(m_crystalPlanId, m_plateId);
	}

	private void OnSBSectHuanShouCrystalPlanChangePlateAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
