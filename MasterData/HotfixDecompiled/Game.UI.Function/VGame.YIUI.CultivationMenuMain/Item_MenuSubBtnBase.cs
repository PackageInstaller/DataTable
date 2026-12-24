namespace VGame.YIUI.CultivationMenuMain
{
	public abstract class Item_MenuSubBtnBase : BaseComponent
	{
		public enum EBtnColor
		{
			blue,
			grey,
			Purple
		}

		public const string PkgName = "CultivationMenuMain";

		public const string ResName = "Item_MenuSubBtn";

		public const string ResLoadPath = "VGameUI/CultivationMenuMain/Prefabs/DependentRes/Item_MenuSubBtn.prefab";

		public UIStateBinder u_ComItem_MenuSubBtnUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_MenuSubBtnUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_MenuSubBtnBase)(this)).u_ComItem_MenuSubBtnUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_MenuSubBtnUIStateBinder")));
			((Item_MenuSubBtnBase)(this)).u_ComItem_MenuSubBtnUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_MenuSubBtnUIAnimationAdapter")));
			((Item_MenuSubBtnBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Item_MenuSubBtnBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_MenuSubBtnBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_MenuSubBtnBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_MenuSubBtnBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_MenuSubBtnBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateBtnColor(EBtnColor stateEnum)
		{
			((UIStateBinder)(((Item_MenuSubBtnBase)(this)).u_ComItem_MenuSubBtnUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
