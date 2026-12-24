namespace VGame.YIUI.CultivationMenuMain
{
	public abstract class Item_MenuMainBtnBase : BaseComponent
	{
		public enum EBtnColor
		{
			blue,
			grey
		}

		public const string PkgName = "CultivationMenuMain";

		public const string ResName = "Item_MenuMainBtn";

		public const string ResLoadPath = "VGameUI/CultivationMenuMain/Prefabs/DependentRes/Item_MenuMainBtn.prefab";

		public UIStateBinder u_ComItem_MenuMainBtnUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_MenuMainBtnUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_MenuMainBtnBase)(this)).u_ComItem_MenuMainBtnUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_MenuMainBtnUIStateBinder")));
			((Item_MenuMainBtnBase)(this)).u_ComItem_MenuMainBtnUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_MenuMainBtnUIAnimationAdapter")));
			((Item_MenuMainBtnBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Item_MenuMainBtnBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_MenuMainBtnBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_MenuMainBtnBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_MenuMainBtnBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_MenuMainBtnBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateBtnColor(EBtnColor stateEnum)
		{
			((UIStateBinder)(((Item_MenuMainBtnBase)(this)).u_ComItem_MenuMainBtnUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
