namespace VGame.YIUI.Phone
{
	public abstract class FriendViewItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "FriendViewItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/FriendViewItem.prefab";

		public RectTransform u_ComRedpointRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickableUIButton { get; private set; }

		public FriendHeadIcon u_UIFriendHeadIcon { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((FriendViewItemBase)(this)).u_ComRedpointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRedpointRectTransform")));
			((FriendViewItemBase)(this)).u_ComTxtContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtContentTextMeshProUGUI")));
			((FriendViewItemBase)(this)).u_ComTxtNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI")));
			((FriendViewItemBase)(this)).u_ComClickableUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableUIButton")));
			((FriendViewItemBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((FriendViewItemBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((FriendViewItemBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
			((FriendViewItemBase)(this)).u_UIFriendHeadIcon = (FriendHeadIcon)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<FriendHeadIcon>((string)("FriendHeadIcon")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((FriendViewItemBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((FriendViewItemBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}
	}
}
