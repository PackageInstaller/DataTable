using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CrosswordAnswerCompNetTask : NetWorkTaskBase
{
	private int m_mapId;

	private List<int> m_answerList;

	public CrosswordAnswerCompNetTask(int _1, List<int> _1)
	{
		m_mapId = _1;
		List<int> list = new List<int>();
		foreach (int item in GameStaticVar.gamePlayer._0024nkD())
		{
			ConfigDataCrosswordAnswerInfo configDataCrosswordAnswerInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordAnswerInfo(item);
			if (configDataCrosswordAnswerInfo != null && configDataCrosswordAnswerInfo.MapId != _1)
			{
				list.Add(item);
			}
		}
		list.AddRange(_1);
		m_answerList = list;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCrosswordSentenceGameFinishReq(m_answerList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCrosswordSentenceGameFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCrosswordSentenceGameFinishAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
