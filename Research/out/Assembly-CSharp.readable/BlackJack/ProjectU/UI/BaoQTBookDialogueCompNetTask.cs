using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BaoQTBookDialogueCompNetTask : NetWorkTaskBase
{
	private int m_bookDialogueId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BaoQTBookDialogueCompNetTask(int p1)
	{
		m_bookDialogueId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBaoQingTianBookDialogueCompleteReq(m_bookDialogueId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBaoQingTianBookDialogueCompleteAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBaoQingTianBookDialogueCompleteAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
