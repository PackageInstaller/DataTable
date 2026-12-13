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

	public HuanShouEquipCrystalNetTask(int _1, int _1, long _1)
	{
		m_crystalPlanIndex = _1;
		m_crystalSlotIndex = _1;
		m_crystalInsId = _1;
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

	private void OnNetAck(int _1, int _1, int _1, long _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
