using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouEquipCrystalNetTask : NetWorkTaskBase
{
	private int m_crystalPlanIndex;

	private int m_crystalSlotIndex;

	private long m_crystalInsId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public HuanShouEquipCrystalNetTask(int p1, int p2, long p3)
	{
		m_crystalPlanIndex = p1;
		m_crystalSlotIndex = p2;
		m_crystalInsId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalPlanEquipCrystalReq(m_crystalPlanIndex, m_crystalSlotIndex, m_crystalInsId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalPlanEquipCrystalAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalPlanEquipCrystalAck -= OnNetAck;
	}

	private void OnNetAck(int p1, int p2, int p3, long p4)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
