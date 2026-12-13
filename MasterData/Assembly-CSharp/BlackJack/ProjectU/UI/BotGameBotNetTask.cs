using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameBotNetTask : NetWorkTaskBase
{
	private string m_userId;

	private int m_totalBotCount;

	private bool m_showErrorCode;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BotGameBotNetTask(string _1, int _1, bool _1 = false)
	{
		m_userId = _1;
		m_totalBotCount = _1;
		m_showErrorCode = _1;
	}

	protected override bool StartNetWorking()
	{
		int value = 0;
		if (!BotGameUtility.GetMyBotUserInfos().TryGetValue(m_userId, out value))
		{
			value = 0;
		}
		return m_playerContext.SendBotGameBotReq(m_userId, Mathf.Abs(m_totalBotCount - value), m_totalBotCount >= value);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameBotAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameBotAck -= OnNetAck;
	}

	private void OnNetAck(int _1)
	{
		Result = _1;
		if (Result != 0 && m_showErrorCode)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
