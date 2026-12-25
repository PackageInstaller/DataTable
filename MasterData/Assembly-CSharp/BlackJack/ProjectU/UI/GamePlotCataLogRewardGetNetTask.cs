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

	public GamePlotCataLogRewardGetNetTask(int p1, int p2)
	{
		CatalogId = p1;
		Percent = p2;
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

	private void OnStorySummaryCataLogRewardGetAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
