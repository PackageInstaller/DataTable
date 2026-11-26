using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class pageSoulEssenceMaterialOptions : UIOptions
{
	public int funcType;

	public List<SoulEssenceManager.SelectItem> selectItems;

	public int soulEssenceGuid;

	public Action<List<SoulEssenceManager.SelectItem>> onSelectItemChange;

	public Func<CellSoulEssenceSubmitItemParams, int, bool> onLevelMaterialSelectDelta;

	public Func<CellSoulEssenceSubmitItemParams, int, bool> onStarMaterialSelectDelta;

	public override void OnReset()
	{
		base.OnReset();
		funcType = 0;
		selectItems = null;
		soulEssenceGuid = 0;
		onSelectItemChange = null;
		onLevelMaterialSelectDelta = null;
		onStarMaterialSelectDelta = null;
	}
}
