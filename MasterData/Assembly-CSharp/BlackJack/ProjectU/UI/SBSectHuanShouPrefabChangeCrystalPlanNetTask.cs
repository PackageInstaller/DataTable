using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectHuanShouPrefabChangeCrystalPlanNetTask : NetWorkTaskBase
{
	private int m_prefabIdx;

	private int m_planId;

	public SBSectHuanShouPrefabChangeCrystalPlanNetTask(int _1, int _1)
	{
		m_prefabIdx = _1;
		m_planId = _1;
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

	private void OnSBSectHuanShouCrystalPlanChangePlateAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
