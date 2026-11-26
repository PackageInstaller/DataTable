using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAttrItem : UILuaModule
{
	public class CellAttrItemParams : UIOptions
	{
		public string attrIcon;

		public string name;

		public string value;

		public int attrId;

		public override void OnReset()
		{
			base.OnReset();
			attrIcon = "";
			name = "";
			value = "";
			attrId = 0;
		}
	}

	public override void SetUiName()
	{
		uiName = "cellAttrItem";
	}
}
