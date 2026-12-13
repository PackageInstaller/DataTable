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

	public StarCrystalBatchUpReqNetTask(int _1, int _1, int _1, IEnumerable<BagItem> _1)
	{
		charId = _1;
		slotId = _1;
		materialId = _1;
		lowMaterials = _1;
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

	private void OnBatchUpReqAck(int _1, int _1, int _1, int _1, int _1, int _1, int _1, IEnumerable<BagItem> _1)
	{
		Result = _1;
		rawStarCrystalId = _1;
		afterSparkleUpStarCrystalId = _1;
		slotType = _1;
		OnTransactionComplete();
	}
}
