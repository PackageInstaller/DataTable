using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceRecommendParams : UIModuleOptions
{
	public ulong heroGuid;

	public Action<int> onClickRecommendItem;

	public Action onClickClose;

	public override void OnReset()
	{
		base.OnReset();
		heroGuid = 0uL;
		onClickRecommendItem = null;
		onClickClose = null;
	}
}
