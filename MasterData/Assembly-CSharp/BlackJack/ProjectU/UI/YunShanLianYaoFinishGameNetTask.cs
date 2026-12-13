using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class YunShanLianYaoFinishGameNetTask : YunShanNetTaskBase<YunShanLianYaoFinishGameNetTask>
{
	public YunShanRefineDemonSingleGameStatistic m_gameStatistic;

	public int entryId { get; private set; }

	public YunShanLianYaoFinishGameNetTask(int _1, YunShanRefineDemonSingleGameStatistic _1)
	{
		entryId = _1;
		m_gameStatistic = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanRefineDemonSingleFinishReq(entryId, m_gameStatistic);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanRefineDemonSingleFinish += OnYunShanRefineDemonSingleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanRefineDemonSingleFinish -= OnYunShanRefineDemonSingleFinishAck;
	}

	private void OnYunShanRefineDemonSingleFinishAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
