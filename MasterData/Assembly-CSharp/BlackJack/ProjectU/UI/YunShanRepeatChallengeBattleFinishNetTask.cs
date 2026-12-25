using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class YunShanRepeatChallengeBattleFinishNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private BattleRecord m_record;

	private CliqueChallengeBattleFinishInterfaceInfo m_info;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> CompletedRewards { get; set; }

	public YunShanRepeatChallengeBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_record = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanRepeatBattleFinishReq(m_levelId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanRepeatBattleFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanRepeatBattleFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		CompletedRewards = p3;
		OnTransactionComplete();
	}
}
