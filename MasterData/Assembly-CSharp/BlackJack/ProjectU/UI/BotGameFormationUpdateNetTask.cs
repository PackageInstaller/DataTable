using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationUpdateNetTask : NetWorkTaskBase
{
	private List<int> m_charIdList;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BotGameFormationUpdateNetTask(List<int> _1)
	{
		m_charIdList = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameFormationUpdateReq(m_charIdList);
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

	private void OnNetAck(int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
