using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenPvpStartMatchNetTask : NetWorkTaskBase<SouShenPvpStartMatchNetTask>
{
	private int m_cardGroupId;

	private int m_preCardGroupId;

	private int m_effectId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int ExpectWaitingTime { get; private set; }

	public SouShenPvpStartMatchNetTask(int p1, int p2, int p3)
	{
		m_cardGroupId = p1;
		m_preCardGroupId = p2;
		m_effectId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenPVPMatchingReq(m_cardGroupId, m_preCardGroupId, m_effectId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenPvPMatchingAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenPvPMatchingAck -= OnAck;
	}

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		ExpectWaitingTime = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
