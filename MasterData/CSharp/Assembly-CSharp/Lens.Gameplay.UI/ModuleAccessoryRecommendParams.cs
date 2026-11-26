using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleAccessoryRecommendParams : UIModuleOptions
{
	public ulong heroGuid;

	public int accessoryType;

	public Action<List<CellBasicItemParams>, bool, List<int>, int> onRecommendFilterChanged;

	public Action onClearRecommendFilter;

	public Action onPageClose;

	public Action onClickClose;

	public int initialRecommendIndex = -1;

	public override void OnReset()
	{
		base.OnReset();
		heroGuid = 0uL;
		accessoryType = 0;
		onRecommendFilterChanged = null;
		onClearRecommendFilter = null;
		onPageClose = null;
		onClickClose = null;
		initialRecommendIndex = -1;
	}
}
