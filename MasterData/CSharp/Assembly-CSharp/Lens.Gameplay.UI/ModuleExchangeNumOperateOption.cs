using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI;

public class ModuleExchangeNumOperateOption : UIModuleOptions
{
	public HomeExchangeBagItemData data;

	public int maxNum;

	public Action OnCloseCallback;

	public override void OnReset()
	{
		base.OnReset();
		data = default;
		maxNum = 0;
		OnCloseCallback = null;
	}
}
