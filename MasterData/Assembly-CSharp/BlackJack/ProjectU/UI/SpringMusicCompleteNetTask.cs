using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SpringMusicCompleteNetTask : NetWorkTaskBase
{
	private int m_songId;

	private int m_score;

	private int m_comboCount;

	private int m_hitCount;

	private MusicalEvaluateType m_evaluate;

	public List<BagItem> ResponseBagItems { get; private set; }

	public SpringMusicCompleteNetTask(int p1, int p2, int p3, int p4, MusicalEvaluateType p5)
	{
		m_songId = p1;
		m_score = p2;
		m_comboCount = p3;
		m_hitCount = p4;
		m_evaluate = p5;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCompletedLionDanceAck += OnCompletedLionDanceAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCompletedLionDanceAck -= OnCompletedLionDanceAck;
		}
	}

	protected void OnCompletedLionDanceAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		ResponseBagItems = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCompletedLionDanceReq(m_songId, m_score, (int)m_evaluate, m_comboCount, m_hitCount);
	}
}
