using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameGetChampionsReqNetTask : NetWorkTaskBase<BotGameGetChampionsReqNetTask>
{
	private int m_gameModeType;

	public List<BotGameChampionRedisInfo> ChampionList { get; private set; }

	public BotGameGetChampionsReqNetTask(int p1)
	{
		m_gameModeType = p1;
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

	private void OnBotGameGetChampionsNetAck(int p1, List<BotGameChampionRedisInfo> p2)
	{
		Result = p1;
		ChampionList = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
