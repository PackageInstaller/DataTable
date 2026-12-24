namespace VGame.YIUI.SocialContact
{
	public abstract class FriendListItemBase : BaseComponent
	{
		public const string PkgName = "SocialContact";

		public const string ResName = "FriendListItem";

		public const string ResLoadPath = "VGameUI/SocialContact/Prefabs/DependentRes/Item/FriendListItem.prefab";

		public TextMeshProUGUI u_ComU_FriendName { get; private set; }

		public RectTransform u_ComHotRectTransform { get; private set; }

		public UIButton u_ComCloseYIUIButton { get; private set; }

		public UIButton u_ComConfirmYIUIButton { get; private set; }

		public RectTransform u_ComU_DeleteObj { get; private set; }

		public RectTransform u_ComU_RefuseObj { get; private set; }

		public RectTransform u_ComU_AgreeObj { get; private set; }

		public UIButton u_ComBgUIButton { get; private set; }

		public UIStateBinder u_ComSelect { get; private set; }

		public UIEventP0 u_EventU_AgreeBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventU_AgreeBtnClickHandle { get; private set; }

		public UIEventP0 u_EventU_RefuseBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventU_RefuseBtnClickHandle { get; private set; }

		public UIEventP0 u_EventU_DeleteBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventU_DeleteBtnClickHandle { get; private set; }

		public UIEventP0 u_EventItemBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventItemBtnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((FriendListItemBase)(this)).u_ComU_FriendName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_FriendName")));
			((FriendListItemBase)(this)).u_ComHotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHotRectTransform")));
			((FriendListItemBase)(this)).u_ComCloseYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseYIUIButton")));
			((FriendListItemBase)(this)).u_ComConfirmYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComConfirmYIUIButton")));
			((FriendListItemBase)(this)).u_ComU_DeleteObj = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComU_DeleteObj")));
			((FriendListItemBase)(this)).u_ComU_RefuseObj = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComU_RefuseObj")));
			((FriendListItemBase)(this)).u_ComU_AgreeObj = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComU_AgreeObj")));
			((FriendListItemBase)(this)).u_ComBgUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBgUIButton")));
			((FriendListItemBase)(this)).u_ComSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelect")));
			((FriendListItemBase)(this)).u_EventU_AgreeBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_AgreeBtnClick")));
			((FriendListItemBase)(this)).u_EventU_AgreeBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((FriendListItemBase)(this)).u_EventU_AgreeBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_AgreeBtnClickAction))));
			((FriendListItemBase)(this)).u_EventU_RefuseBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_RefuseBtnClick")));
			((FriendListItemBase)(this)).u_EventU_RefuseBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((FriendListItemBase)(this)).u_EventU_RefuseBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_RefuseBtnClickAction))));
			((FriendListItemBase)(this)).u_EventU_DeleteBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_DeleteBtnClick")));
			((FriendListItemBase)(this)).u_EventU_DeleteBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((FriendListItemBase)(this)).u_EventU_DeleteBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_DeleteBtnClickAction))));
			((FriendListItemBase)(this)).u_EventItemBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventItemBtnClick")));
			((FriendListItemBase)(this)).u_EventItemBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((FriendListItemBase)(this)).u_EventItemBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventItemBtnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((FriendListItemBase)(this)).u_EventU_AgreeBtnClick)).Remove((UIEventHandleP0)(((FriendListItemBase)(this)).u_EventU_AgreeBtnClickHandle));
			((UIEventP0)(((FriendListItemBase)(this)).u_EventU_RefuseBtnClick)).Remove((UIEventHandleP0)(((FriendListItemBase)(this)).u_EventU_RefuseBtnClickHandle));
			((UIEventP0)(((FriendListItemBase)(this)).u_EventU_DeleteBtnClick)).Remove((UIEventHandleP0)(((FriendListItemBase)(this)).u_EventU_DeleteBtnClickHandle));
			((UIEventP0)(((FriendListItemBase)(this)).u_EventItemBtnClick)).Remove((UIEventHandleP0)(((FriendListItemBase)(this)).u_EventItemBtnClickHandle));
		}

		protected virtual void OnEventU_AgreeBtnClickAction()
		{
		}

		protected virtual void OnEventU_RefuseBtnClickAction()
		{
		}

		protected virtual void OnEventU_DeleteBtnClickAction()
		{
		}

		protected virtual void OnEventItemBtnClickAction()
		{
		}
	}
}
