using Lens.Framework;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildProductDataFromLua : IClass
{
	public HomeBuildProductState state;

	public int finishCount;

	public int restCount;

	public float amount;

	public string iconPath;

	public string filterIconPath;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		state = HomeBuildProductState.NONE;
		finishCount = 0;
		restCount = 0;
		amount = 0f;
		iconPath = null;
		filterIconPath = null;
	}

	public void SyncStateFromLua()
	{
		state = TempHomeBuildDataFromLua.state;
		finishCount = TempHomeBuildDataFromLua.finishCount;
		restCount = TempHomeBuildDataFromLua.restCount;
		amount = TempHomeBuildDataFromLua.amount;
		iconPath = TempHomeBuildDataFromLua.iconPath;
		filterIconPath = TempHomeBuildDataFromLua.filterIconPath;
	}
}
