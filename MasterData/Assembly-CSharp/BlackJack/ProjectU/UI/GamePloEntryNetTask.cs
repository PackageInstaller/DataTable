using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class GamePloEntryNetTask : NetWorkTaskBase<GamePloEntryNetTask>
{
	public int EntryId { get; private set; }

	public List<StorySummaryItemOfClientInfo> StorySummaryItemOfClientInfos { get; private set; }

	public GamePloEntryNetTask(int p1)
	{
		EntryId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnStorySummaryItemDataAck += OnStorySummaryItemDataAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnStorySummaryItemDataAck -= OnStorySummaryItemDataAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendStorySummaryItemDataReq(EntryId);
	}

	private void OnStorySummaryItemDataAck(int p1, List<StorySummaryItemOfClientInfo> p2)
	{
		Result = p1;
		StorySummaryItemOfClientInfos = p2;
		OnTransactionComplete();
	}
}
