using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class YiJianLuLevelStartNetTask : NetWorkTaskBase
{
	public int LevelId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public YiJianLuLevelStartNetTask(int _1)
	{
		LevelId = _1;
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

	protected void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSwordCompetitionPointStartReq(LevelId);
	}
}
