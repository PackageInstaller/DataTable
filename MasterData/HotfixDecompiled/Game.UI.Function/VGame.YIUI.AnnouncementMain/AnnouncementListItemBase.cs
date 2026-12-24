namespace VGame.YIUI.AnnouncementMain
{
	public abstract class AnnouncementListItemBase : BaseComponent
	{
		public const string PkgName = "AnnouncementMain";

		public const string ResName = "AnnouncementListItem";

		public const string ResLoadPath = "VGameUI/AnnouncementMain/Prefabs/DependentRes/AnnouncementListItem.prefab";

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public Image u_ComIcon_InfoImage { get; private set; }

		public Image u_ComImg_StarImage { get; private set; }

		public UIStateBinder u_ComIconstyleswitch { get; private set; }

		public UIStateBinder u_ComSelectstateswitch { get; private set; }

		public UIButton u_ComAnnouncementListItemUIButton { get; private set; }

		public UIEventP0 u_EventNoticeMainListItemClick { get; private set; }

		protected UIEventHandleP0 u_EventNoticeMainListItemClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((AnnouncementListItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((AnnouncementListItemBase)(this)).u_ComIcon_InfoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_InfoImage")));
			((AnnouncementListItemBase)(this)).u_ComImg_StarImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_StarImage")));
			((AnnouncementListItemBase)(this)).u_ComIconstyleswitch = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconstyleswitch")));
			((AnnouncementListItemBase)(this)).u_ComSelectstateswitch = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectstateswitch")));
			((AnnouncementListItemBase)(this)).u_ComAnnouncementListItemUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComAnnouncementListItemUIButton")));
			((AnnouncementListItemBase)(this)).u_EventNoticeMainListItemClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventNoticeMainListItemClick")));
			((AnnouncementListItemBase)(this)).u_EventNoticeMainListItemClickHandle = (UIEventHandleP0)(((UIEventP0)(((AnnouncementListItemBase)(this)).u_EventNoticeMainListItemClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventNoticeMainListItemClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((AnnouncementListItemBase)(this)).u_EventNoticeMainListItemClick)).Remove((UIEventHandleP0)(((AnnouncementListItemBase)(this)).u_EventNoticeMainListItemClickHandle));
		}

		protected virtual void OnEventNoticeMainListItemClickAction()
		{
		}
	}
}
