using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class YiJianLuLevelStartNetTask : NetWorkTaskBase
{
	public int LevelId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public YiJianLuLevelStartNetTask(int p1)
	{
		LevelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSwordCompetitionPointStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSwordCompetitionPointStartAck -= OnAck;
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
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSwordCompetitionPointStartReq(LevelId);
	}
}
