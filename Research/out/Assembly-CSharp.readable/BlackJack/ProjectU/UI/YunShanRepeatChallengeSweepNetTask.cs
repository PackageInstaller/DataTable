using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class YunShanRepeatChallengeSweepNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> RewardList { get; set; }

	public YunShanRepeatChallengeSweepNetTask(int p1)
	{
		m_levelId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanRepeatBattleSweepReq(m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanRepeatBattleSweepAck += OnSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanRepeatBattleSweepAck -= OnSweepAck;
	}

	private void OnSweepAck(int p1, int p2, List<BagItem> p3)
	{
		if (p3 != null)
		{
			RewardList = p3;
		}
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
