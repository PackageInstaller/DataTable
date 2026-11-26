using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public sealed class MapExplorationInfoPageData
{
	public int ContextSceneId;

	public string Title = string.Empty;

	public float ProgressFill;

	public string ProgressPercentText = string.Empty;

	public readonly List<MapExplorationSummaryCellData> SummaryItems = new List<MapExplorationSummaryCellData>();

	public readonly List<MapExplorationSectionCellData> SectionItems = new List<MapExplorationSectionCellData>();
}
