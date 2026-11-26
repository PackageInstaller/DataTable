using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageMultipleTeamChangeLevelParam : UIModuleOptions
{
	public int systemId;

	public List<string> tabNameList;

	public List<List<CellMultipleTeamLevelItemParam>> levelList;

	public int defaultTabIndex;

	public int defaultLevelIndex;

	public override void OnReset()
	{
		base.OnReset();
		systemId = 0;
		tabNameList = null;
		levelList = null;
		defaultTabIndex = 0;
		defaultLevelIndex = -1;
	}
}
