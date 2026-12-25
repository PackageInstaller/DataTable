using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectHuanShouCrystalPlanChangePlateNetTask : NetWorkTaskBase
{
	private int m_crystalPlanId;

	private int m_plateId;

	public SBSectHuanShouCrystalPlanChangePlateNetTask(int p1, int p2)
	{
		m_crystalPlanId = p1;
		m_plateId = p2;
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

	private void OnSBSectHuanShouCrystalPlanChangePlateAck(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
