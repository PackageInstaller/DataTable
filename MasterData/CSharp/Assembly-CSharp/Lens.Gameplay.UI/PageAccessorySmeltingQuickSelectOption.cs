using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAccessorySmeltingQuickSelectOption : UIOptions
{
	public List<PageAccessorySmeltingQuickSelect.EFilterType> EnabledFilterTypes;

	public Action<PageAccessorySmeltingQuickSelect.QuickSelectFilterResult> OnConfirm;

	public PageAccessorySmeltingQuickSelect.QuickSelectFilterResult EnterData;

	public override void OnReset()
	{
		base.OnReset();
		OnConfirm = null;
		EnterData = null;
		EnabledFilterTypes = null;
	}
}
