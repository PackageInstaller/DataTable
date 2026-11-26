using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleBagTip : UILuaModule
{
	public class ModuleBagTipParams : UIOptions
	{
		public int itemType;

		public int itemId;

		public bool hideFuncBtn;

		public override void OnReset()
		{
			base.OnReset();
			itemType = 0;
			itemId = 0;
			hideFuncBtn = false;
		}
	}

	public override void SetUiName()
	{
		uiName = "moduleBagTip";
	}
}
