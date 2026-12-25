using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouUnequipCrystalNetTask : NetWorkTaskBase
{
	private int m_crystalPlanIndex;

	private int m_crystalSlotIndex;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public HuanShouUnequipCrystalNetTask(int p1, int p2)
	{
		m_crystalPlanIndex = p1;
		m_crystalSlotIndex = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalPlanUnequipCrystalReq(m_crystalPlanIndex, m_crystalSlotIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalPlanUnequipCrystalAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalPlanUnequipCrystalAck -= OnNetAck;
	}

	private void OnNetAck(int p1, int p2, int p3)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
