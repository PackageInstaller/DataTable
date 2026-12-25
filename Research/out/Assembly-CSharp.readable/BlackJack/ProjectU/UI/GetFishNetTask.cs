using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetFishNetTask : NetWorkTaskBase
{
	private List<int> m_fish;

	private int m_levelId;

	private int m_score;

	public GetFishNetTask(int p1, int p2, List<int> p3)
	{
		m_levelId = p1;
		m_score = p2;
		m_fish = p3;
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

	protected void OnItemUserAck(int p1, int p2, int p3, List<int> p4)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFishGameFinishReq(m_levelId, m_score, m_fish);
	}
}
