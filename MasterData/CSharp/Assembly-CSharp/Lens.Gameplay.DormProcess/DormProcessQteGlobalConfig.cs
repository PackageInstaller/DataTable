using System;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessQteGlobalConfig
{
	public int settlementThresholdTimes;

	public int successSettlementJumpFragId;

	public int failSettlementJumpFragId;

	public GameObject uiPrefab;
}
