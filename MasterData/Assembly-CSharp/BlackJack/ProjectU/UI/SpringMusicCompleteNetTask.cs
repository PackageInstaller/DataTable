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

	public SpringMusicCompleteNetTask(int _1, int _1, int _1, int _1, MusicalEvaluateType _1)
	{
		m_songId = _1;
		m_score = _1;
		m_comboCount = _1;
		m_hitCount = _1;
		m_evaluate = _1;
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

	protected void OnCompletedLionDanceAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		ResponseBagItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCompletedLionDanceReq(m_songId, m_score, (int)m_evaluate, m_comboCount, m_hitCount);
	}
}
