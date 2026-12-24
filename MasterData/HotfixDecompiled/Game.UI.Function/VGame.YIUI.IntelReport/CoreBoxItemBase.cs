namespace VGame.YIUI.IntelReport
{
	public abstract class CoreBoxItemBase : BaseComponent
	{
		public const string PkgName = "IntelReport";

		public const string ResName = "CoreBoxItem";

		public const string ResLoadPath = "VGameUI/IntelReport/Prefabs/DependentRes/CoreBoxItem.prefab";

		public UIStateBinder u_ComUIstate { get; private set; }

		public Item_CoreBox u_UIItem_CoreBox { get; private set; }

		protected sealed override void UIBind()
		{
			((CoreBoxItemBase)(this)).u_ComUIstate = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUIstate")));
			((CoreBoxItemBase)(this)).u_UIItem_CoreBox = (Item_CoreBox)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreBox>((string)("Item_CoreBox")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
