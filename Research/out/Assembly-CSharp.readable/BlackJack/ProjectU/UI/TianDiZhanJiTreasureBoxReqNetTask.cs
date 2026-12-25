using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiTreasureBoxReqNetTask : TianDiZhanJiNetTaskBase<TianDiZhanJiTreasureBoxReqNetTask>
{
	public int ActivityId { get; private set; }

	public int TreasureBoxSectionId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public TianDiZhanJiTreasureBoxReqNetTask(int p1, int p2)
	{
		ActivityId = p1;
		TreasureBoxSectionId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUnrealSeaTreasureBoxSectionAck += OnTreasureBoxSectionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUnrealSeaTreasureBoxSectionAck -= OnTreasureBoxSectionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return playerContext.SendUnrealSeaTreasureBoxReq(ActivityId, TreasureBoxSectionId);
	}

	private void OnTreasureBoxSectionAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		Result = p1;
		ActivityId = p2;
		TreasureBoxSectionId = p3;
		Rewards = p4;
		OnTransactionComplete();
	}
}
