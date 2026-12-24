namespace VGame.YIUI.Common
{
	public abstract class Item_Excard_6Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Excard_6";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Excard_6.prefab";

		public UIBindCDETable u_ComItem_ExpCard_5UIBindCDETable { get; private set; }

		public Animator u_ComItem_Excard_6Animator { get; private set; }

		public RectTransform u_ComTransitionRectTransform { get; private set; }

		public Item_ExpCard_5 u_UIItem_ExpCard_5 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Excard_6Base)(this)).u_ComItem_ExpCard_5UIBindCDETable = (UIBindCDETable)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIBindCDETable>((string)("u_ComItem_ExpCard_5UIBindCDETable")));
			((Item_Excard_6Base)(this)).u_ComItem_Excard_6Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Excard_6Animator")));
			((Item_Excard_6Base)(this)).u_ComTransitionRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTransitionRectTransform")));
			((Item_Excard_6Base)(this)).u_UIItem_ExpCard_5 = (Item_ExpCard_5)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_5>((string)("Item_ExpCard_5")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
