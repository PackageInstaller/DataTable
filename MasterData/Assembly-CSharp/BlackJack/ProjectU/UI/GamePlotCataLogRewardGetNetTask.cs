using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class GamePlotCataLogRewardGetNetTask : NetWorkTaskBase<GamePlotCataLogRewardGetNetTask>
{
	public int CatalogId { get; private set; }

	public int Percent { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public GamePlotCataLogRewardGetNetTask(int _1, int _1)
	{
		CatalogId = _1;
		Percent = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnStorySummaryCataLogRewardGetAck += OnStorySummaryCataLogRewardGetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnStorySummaryCataLogRewardGetAck -= OnStorySummaryCataLogRewardGetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendStorySummaryCataLogRewardGetReq(CatalogId, Percent);
	}

	private void OnStorySummaryCataLogRewardGetAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
