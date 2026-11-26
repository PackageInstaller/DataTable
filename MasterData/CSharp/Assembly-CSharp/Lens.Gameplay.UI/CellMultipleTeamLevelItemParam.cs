using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamLevelItemParam : UIModuleOptions
{
	public List<CellMultipleTeamDiffItemParam> diffList;

	public int defaultSelectDiffIndex;

	public int sort;

	public override void OnReset()
	{
		base.OnReset();
		diffList = null;
		defaultSelectDiffIndex = -1;
		sort = 0;
	}
}
