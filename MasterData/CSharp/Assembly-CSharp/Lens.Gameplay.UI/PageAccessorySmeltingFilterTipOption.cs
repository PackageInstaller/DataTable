using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAccessorySmeltingFilterTipOption : UIOptions
{
	public List<ModuleAccessorySmeltingSortFilter.FilterTypeData> FilterTypeData;

	public Action OnConfirm;

	public override void OnReset()
	{
		base.OnReset();
		FilterTypeData = null;
		OnConfirm = null;
	}
}
