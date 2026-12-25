using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationUpdateNetTask : NetWorkTaskBase
{
	private List<int> m_charIdList;

	private List<int> m_hiddenCharIds;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BotGameFormationUpdateNetTask(List<int> p1, List<int> p2 = null)
	{
		m_charIdList = p1;
		m_hiddenCharIds = ((p2 == null) ? null : new List<int>(p2));
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameFormationUpdateReq(m_charIdList, m_hiddenCharIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameFormationUpdateAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameFormationUpdateAck -= OnNetAck;
	}

	private void OnNetAck(int p1)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
