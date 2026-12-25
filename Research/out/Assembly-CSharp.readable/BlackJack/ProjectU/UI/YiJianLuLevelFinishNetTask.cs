using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class YiJianLuLevelFinishNetTask : NetWorkTaskBase
{
	public int LevelId { get; private set; }

	public BattleRecord BattleRecord { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public YiJianLuLevelFinishNetTask(int p1, BattleRecord p2)
	{
		LevelId = p1;
		BattleRecord = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSwordCompetitionPointFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSwordCompetitionPointFinishAck -= OnAck;
		}
	}

	protected void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSwordCompetitionPointFinishReq(LevelId, BattleRecord);
	}
}
