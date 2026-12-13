using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenBossChallengeFinishNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private BattleRecord m_record;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public SouShenBossChallengeFinishNetTask(int _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_record = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenBattleFinishReq(m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleFinishAck -= OnAck;
	}

	private void OnAck(int _1, SouShenBattleResultInfo _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
