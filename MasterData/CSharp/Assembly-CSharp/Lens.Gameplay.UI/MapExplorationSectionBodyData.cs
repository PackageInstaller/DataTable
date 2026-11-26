using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public sealed class MapExplorationSectionBodyData
{
	public string SummaryName = string.Empty;

	public string SummaryIconPath = string.Empty;

	public readonly List<MapExplorationCommonItemData> BigBossItems = new List<MapExplorationCommonItemData>();

	public readonly List<MapExplorationCommonItemData> EliteBossItems = new List<MapExplorationCommonItemData>();

	public readonly List<MapExplorationCommonItemData> BuildItems = new List<MapExplorationCommonItemData>();

	public readonly List<MapExplorationCommonItemData> BigPetItems = new List<MapExplorationCommonItemData>();

	public readonly List<MapExplorationCommonItemData> CommonPetItems = new List<MapExplorationCommonItemData>();

	public readonly List<MapExplorationCommonItemData> PhotoItems = new List<MapExplorationCommonItemData>();

	public readonly List<MapExplorationTransferItemData> BigTransferItems = new List<MapExplorationTransferItemData>();

	public readonly List<MapExplorationTransferItemData> LittleTransferItems = new List<MapExplorationTransferItemData>();
}
