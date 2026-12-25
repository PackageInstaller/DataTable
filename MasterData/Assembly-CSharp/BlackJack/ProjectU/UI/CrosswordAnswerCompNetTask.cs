using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CrosswordAnswerCompNetTask : NetWorkTaskBase
{
	private int m_mapId;

	private List<int> m_answerList;

	public CrosswordAnswerCompNetTask(int p1, List<int> p2)
	{
		m_mapId = p1;
		List<int> list = new List<int>();
		foreach (int item in GameStaticVar.gamePlayer._0024fQD())
		{
			ConfigDataCrosswordAnswerInfo configDataCrosswordAnswerInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordAnswerInfo(item);
			if (configDataCrosswordAnswerInfo != null && configDataCrosswordAnswerInfo.MapId != p1)
			{
				list.Add(item);
			}
		}
		list.AddRange(p2);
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
