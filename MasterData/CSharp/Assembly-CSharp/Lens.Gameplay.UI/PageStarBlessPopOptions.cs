using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageStarBlessPopOptions : UIOptions
{
	public bool auto;

	public ulong heroGuid;

	public List<int> runeIdList;

	public string txtTitle;

	public string txtSubTitle;

	public List<CellStarSkillParams> skillData;

	public List<CellAttUpgrateParams> attData;

	public Action callback;

	public override void OnReset()
	{
		base.OnReset();
		auto = false;
		heroGuid = 0uL;
		runeIdList = null;
		txtTitle = null;
		txtSubTitle = null;
		skillData = null;
		attData = null;
		callback = null;
	}
}
