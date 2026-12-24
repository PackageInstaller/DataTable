namespace VGame.YIUI.Common
{
	public abstract class Btn_MenuBase : BaseComponent
	{
		public enum EBtnState
		{
			normal,
			expand
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Menu";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public UIStateBinder u_ComBtnState { get; private set; }

		public UIEventP0 u_EventOpenMenu { get; private set; }

		protected UIEventHandleP0 u_EventOpenMenuHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_MenuBase)(this)).u_ComBtnState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnState")));
			((Btn_MenuBase)(this)).u_EventOpenMenu = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenMenu")));
			((Btn_MenuBase)(this)).u_EventOpenMenuHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_MenuBase)(this)).u_EventOpenMenu)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenMenuAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_MenuBase)(this)).u_EventOpenMenu)).Remove((UIEventHandleP0)(((Btn_MenuBase)(this)).u_EventOpenMenuHandle));
		}

		protected virtual void OnEventOpenMenuAction()
		{
		}

		public virtual void ApplyStateBtnState(EBtnState stateEnum)
		{
			((UIStateBinder)(((Btn_MenuBase)(this)).u_ComBtnState)).ApplyState(((int)stateEnum));
		}
	}
}
