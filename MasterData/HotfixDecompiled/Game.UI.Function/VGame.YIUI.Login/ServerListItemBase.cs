namespace VGame.YIUI.Login
{
	public abstract class ServerListItemBase : BaseComponent
	{
		public const string PkgName = "Login";

		public const string ResName = "ServerListItem";

		public const string ResLoadPath = "VGameUI/Login/Prefabs/Items/ServerListItem.prefab";

		public Image u_ComImage_OnImage { get; private set; }

		public Image u_ComImage_OffImage { get; private set; }

		public TextMeshProUGUI u_ComText_ServerNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComServerListItemUIButton { get; private set; }

		public UIEventP0 u_EventSelectServer { get; private set; }

		protected UIEventHandleP0 u_EventSelectServerHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ServerListItemBase)(this)).u_ComImage_OnImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImage_OnImage")));
			((ServerListItemBase)(this)).u_ComImage_OffImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImage_OffImage")));
			((ServerListItemBase)(this)).u_ComText_ServerNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ServerNameTextMeshProUGUI")));
			((ServerListItemBase)(this)).u_ComServerListItemUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComServerListItemUIButton")));
			((ServerListItemBase)(this)).u_EventSelectServer = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelectServer")));
			((ServerListItemBase)(this)).u_EventSelectServerHandle = (UIEventHandleP0)(((UIEventP0)(((ServerListItemBase)(this)).u_EventSelectServer)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectServerAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ServerListItemBase)(this)).u_EventSelectServer)).Remove((UIEventHandleP0)(((ServerListItemBase)(this)).u_EventSelectServerHandle));
		}

		protected virtual void OnEventSelectServerAction()
		{
		}
	}
}
