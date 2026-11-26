using Azur.Gameplay.Table;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public sealed class ExploreBossSightCellData
{
	public int id;

	public bool toggle_finish;

	public string iconOn = string.Empty;

	public string iconOff = string.Empty;

	public TDExplore data;

	public MapExploreDetailType detailType;
}
