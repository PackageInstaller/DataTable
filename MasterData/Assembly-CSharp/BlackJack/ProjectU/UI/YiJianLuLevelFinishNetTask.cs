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

	public YiJianLuLevelFinishNetTask(int _1, BattleRecord _1)
	{
		LevelId = _1;
		BattleRecord = _1;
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

	protected void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSwordCompetitionPointFinishReq(LevelId, BattleRecord);
	}
}
