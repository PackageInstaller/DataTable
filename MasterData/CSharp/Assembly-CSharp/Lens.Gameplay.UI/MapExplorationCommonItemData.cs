using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI;

public sealed class MapExplorationCommonItemData
{
	public int Id;

	public int Current;

	public int Total;

	public bool Finished;

	public bool Seen;

	public bool Unlocked = true;

	public string Name = string.Empty;

	public string Desc = string.Empty;

	public string ProgressText = string.Empty;

	public string IconPath = string.Empty;

	public string IconOn = string.Empty;

	public string IconOff = string.Empty;

	public string LockText = string.Empty;

	public string TipsText = string.Empty;

	public TDExplore ExploreData;
}
