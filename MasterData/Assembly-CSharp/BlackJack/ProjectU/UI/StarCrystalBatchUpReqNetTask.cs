using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class StarCrystalBatchUpReqNetTask : NetWorkTaskBase
{
	public int charId { get; private set; }

	public int slotId { get; private set; }

	public int materialId { get; private set; }

	public IEnumerable<BagItem> lowMaterials { get; private set; }

	public int rawStarCrystalId { get; private set; }

	public int afterSparkleUpStarCrystalId { get; private set; }

	public int slotType { get; private set; }

	public StarCrystalBatchUpReqNetTask(int p1, int p2, int p3, IEnumerable<BagItem> p4)
	{
		charId = p1;
		slotId = p2;
		materialId = p3;
		lowMaterials = p4;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCharacterStarCrystalCondenseSparkleUpReq(charId, slotId, materialId, lowMaterials);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCharacterStarCrystalCondenseSparkleUpAck += OnBatchUpReqAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCharacterStarCrystalCondenseSparkleUpAck -= OnBatchUpReqAck;
	}

	private void OnBatchUpReqAck(int p1, int p2, int p3, int p4, int p5, int p6, int p7, IEnumerable<BagItem> p8)
	{
		Result = p1;
		rawStarCrystalId = p5;
		afterSparkleUpStarCrystalId = p6;
		slotType = p7;
		OnTransactionComplete();
	}
}
