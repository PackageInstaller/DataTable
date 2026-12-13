using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiTreasureBoxReqNetTask : TianDiZhanJiNetTaskBase<TianDiZhanJiTreasureBoxReqNetTask>
{
	public int ActivityId { get; private set; }

	public int TreasureBoxSectionId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public TianDiZhanJiTreasureBoxReqNetTask(int _1, int _1)
	{
		ActivityId = _1;
		TreasureBoxSectionId = _1;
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

	private void OnTreasureBoxSectionAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		ActivityId = _1;
		TreasureBoxSectionId = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
