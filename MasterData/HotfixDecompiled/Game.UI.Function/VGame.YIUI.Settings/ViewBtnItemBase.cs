namespace VGame.YIUI.Settings
{
	public abstract class ViewBtnItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "ViewBtnItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/ViewBtnItem.prefab";

		public TextMeshProUGUI u_ComTxt_ViewTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventOnClickViewURL { get; private set; }

		protected UIEventHandleP0 u_EventOnClickViewURLHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ViewBtnItemBase)(this)).u_ComTxt_ViewTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ViewTextMeshProUGUI")));
			((ViewBtnItemBase)(this)).u_EventOnClickViewURL = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClickViewURL")));
			((ViewBtnItemBase)(this)).u_EventOnClickViewURLHandle = (UIEventHandleP0)(((UIEventP0)(((ViewBtnItemBase)(this)).u_EventOnClickViewURL)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickViewURLAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ViewBtnItemBase)(this)).u_EventOnClickViewURL)).Remove((UIEventHandleP0)(((ViewBtnItemBase)(this)).u_EventOnClickViewURLHandle));
		}

		protected virtual void OnEventOnClickViewURLAction()
		{
		}
	}
}
