using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouUnequipCrystalNetTask : NetWorkTaskBase
{
	private int m_crystalPlanIndex;

	private int m_crystalSlotIndex;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public HuanShouUnequipCrystalNetTask(int _1, int _1)
	{
		m_crystalPlanIndex = _1;
		m_crystalSlotIndex = _1;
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

	private void OnNetAck(int _1, int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
