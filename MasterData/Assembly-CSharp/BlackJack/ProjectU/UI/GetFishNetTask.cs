using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetFishNetTask : NetWorkTaskBase
{
	private List<int> m_fish;

	private int m_levelId;

	private int m_score;

	public GetFishNetTask(int _1, int _1, List<int> _1)
	{
		m_levelId = _1;
		m_score = _1;
		m_fish = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventFishGameFinishAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventFishGameFinishAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, int _1, int _1, List<int> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFishGameFinishReq(m_levelId, m_score, m_fish);
	}
}
