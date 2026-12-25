using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectHuanShouPrefabChangeCrystalPlanNetTask : NetWorkTaskBase
{
	private int m_prefabIdx;

	private int m_planId;

	public SBSectHuanShouPrefabChangeCrystalPlanNetTask(int p1, int p2)
	{
		m_prefabIdx = p1;
		m_planId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabChangeCrystalPlanAck += OnSBSectHuanShouCrystalPlanChangePlateAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabChangeCrystalPlanAck -= OnSBSectHuanShouCrystalPlanChangePlateAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouPrefabChangeCrystalPlanReq(m_prefabIdx, m_planId);
	}

	private void OnSBSectHuanShouCrystalPlanChangePlateAck(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
