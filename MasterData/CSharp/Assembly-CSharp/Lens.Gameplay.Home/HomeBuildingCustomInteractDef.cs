using System;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.Home;

public class HomeBuildingCustomInteractDef
{
	public string key;

	public string btnName;

	public string btnIcon;

	public int priority;

	public Func<HomeBuildData, bool> canShow;

	public Action<uint, HomeBuildData> onClick;
}
