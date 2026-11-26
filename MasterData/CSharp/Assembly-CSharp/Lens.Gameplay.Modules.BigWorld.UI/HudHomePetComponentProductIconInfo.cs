using Lens.Framework;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHomePetComponentProductIconInfo : IClass
{
	public string iconPath;

	public string filterIconPath;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		iconPath = null;
		filterIconPath = null;
	}

	public void SyncStateFromLua()
	{
		iconPath = TempHomeBuildDataFromLua.iconPath;
		filterIconPath = TempHomeBuildDataFromLua.filterIconPath;
	}
}
