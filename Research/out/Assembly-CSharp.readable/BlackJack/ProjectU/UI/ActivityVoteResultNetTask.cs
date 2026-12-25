using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteResultNetTask : NetWorkTaskBase<ActivityVoteResultNetTask>
{
	private int m_id;

	public List<KeyValuePair<int, int>> VoteInfo { get; private set; }

	public ActivityVoteResultNetTask(int p1)
	{
		m_id = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendVoteQueryResultReq(m_id);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnVoteQueryResultAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnVoteQueryResultAck -= OnAck;
	}

	private void OnAck(int p1, IDictionary<int, int> p2)
	{
		Result = p1;
		if (p2 != null)
		{
			VoteInfo = new List<KeyValuePair<int, int>>();
			foreach (KeyValuePair<int, int> item in p2)
			{
				VoteInfo.Add(item);
			}
			VoteInfo.Sort((KeyValuePair<int, int> keyValuePair2, KeyValuePair<int, int> keyValuePair) => keyValuePair.Value - keyValuePair2.Value);
		}
		OnTransactionComplete();
	}
}
