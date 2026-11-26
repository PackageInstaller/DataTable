using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSubmitItem : UILuaModule
{
	public class CellSubmitItemParams : UIOptions
	{
		public int itemType;

		public int itemId;

		public int itemGuid;

		public int itemCurNum;

		public int itemNeedNum;

		public int itemMaxNum;

		public int stackIndex;

		public override void OnReset()
		{
			base.OnReset();
			itemType = 0;
			itemId = 0;
			itemCurNum = 0;
			itemNeedNum = 0;
			itemMaxNum = 0;
			stackIndex = 0;
		}
	}

	public override void SetUiName()
	{
		uiName = "cellSubmitItem";
	}
}
