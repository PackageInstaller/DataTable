namespace VGame.YIUI.Settings
{
	public abstract class LogintBtnItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "LogintBtnItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/LogintBtnItem.prefab";

		public TextMeshProUGUI u_ComTxt_LogoutTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickLogoutBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickLogoutBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((LogintBtnItemBase)(this)).u_ComTxt_LogoutTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LogoutTextMeshProUGUI")));
			((LogintBtnItemBase)(this)).u_EventClickLogoutBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickLogoutBtn")));
			((LogintBtnItemBase)(this)).u_EventClickLogoutBtnHandle = (UIEventHandleP0)(((UIEventP0)(((LogintBtnItemBase)(this)).u_EventClickLogoutBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickLogoutBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((LogintBtnItemBase)(this)).u_EventClickLogoutBtn)).Remove((UIEventHandleP0)(((LogintBtnItemBase)(this)).u_EventClickLogoutBtnHandle));
		}

		protected virtual void OnEventClickLogoutBtnAction()
		{
		}
	}
}
