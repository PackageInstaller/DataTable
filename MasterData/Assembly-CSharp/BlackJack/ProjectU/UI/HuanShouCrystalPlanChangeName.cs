using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HuanShouCrystalPlanChangeName : NetWorkTaskBase
{
	private int m_crystalPlanIdx;

	private string m_strName;

	public HuanShouCrystalPlanChangeName(int p1, string p2)
	{
		m_crystalPlanIdx = p1;
		m_strName = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouCrystalPlanChangeNameAck += OnHomeBuildingUpgradeCompleteAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouCrystalPlanChangeNameAck -= OnHomeBuildingUpgradeCompleteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouCrystalPlanChangeNameReq(m_crystalPlanIdx, m_strName);
	}

	private void OnHomeBuildingUpgradeCompleteAck(int p1, int p2, string p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
