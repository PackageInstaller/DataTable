using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameGetChampionsReqNetTask : NetWorkTaskBase<BotGameGetChampionsReqNetTask>
{
	private int m_gameModeType;

	public List<BotGameChampionRedisInfo> ChampionList { get; private set; }

	public BotGameGetChampionsReqNetTask(int _1)
	{
		m_gameModeType = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameGetChampionsReq(m_gameModeType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameGetChampionsAck += OnBotGameGetChampionsNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameGetChampionsAck -= OnBotGameGetChampionsNetAck;
	}

	private void OnBotGameGetChampionsNetAck(int _1, List<BotGameChampionRedisInfo> _1)
	{
		Result = _1;
		ChampionList = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
