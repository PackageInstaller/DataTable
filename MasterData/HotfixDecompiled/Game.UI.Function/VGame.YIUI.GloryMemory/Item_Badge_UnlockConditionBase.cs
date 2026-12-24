namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_Badge_UnlockConditionBase : BaseComponent
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_Badge_UnlockCondition";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_Badge_UnlockCondition.prefab";

		public TextMeshProUGUI u_ComTxt_UnlockTipsTextMeshProUGUI { get; private set; }

		public Item_CheckBox_1 u_UIItem_CheckBox_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Badge_UnlockConditionBase)(this)).u_ComTxt_UnlockTipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_UnlockTipsTextMeshProUGUI")));
			((Item_Badge_UnlockConditionBase)(this)).u_UIItem_CheckBox_1 = (Item_CheckBox_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CheckBox_1>((string)("Item_CheckBox_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
