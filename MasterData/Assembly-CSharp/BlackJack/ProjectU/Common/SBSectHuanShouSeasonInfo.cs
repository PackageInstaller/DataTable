using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouSeasonInfo
{
	public Dictionary<int, SBSectHuanShouPrefabInfo> HuanShouPrefabInfoSlots = new Dictionary<int, SBSectHuanShouPrefabInfo>();

	public Dictionary<int, SBSectHuanShouCrystalPlanInfo> CrystalPlanInfoSlots = new Dictionary<int, SBSectHuanShouCrystalPlanInfo>();

	public Dictionary<int, DateTime> ResourcePointProduceStartTs = new Dictionary<int, DateTime>();

	public int DailyPrayTime;

	public int FormationPrefabIndex;
}
