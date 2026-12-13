using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTalentLevelUpNetTask : NetWorkTaskBase
{
	private int m_talentId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public XuanYuanSwordTalentLevelUpNetTask(int _1)
	{
		m_talentId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendClimbTowerUnlockTalentReq(m_talentId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnClimbTowerUnlockTalentAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnClimbTowerUnlockTalentAck -= OnNetAck;
	}

	private void OnNetAck(int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
