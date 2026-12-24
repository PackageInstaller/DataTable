namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamBadgeBase : BaseComponent
	{
		public enum EIsEmpty
		{
			Yes,
			No
		}

		public enum EIsShowName
		{
			Yes,
			No
		}

		public enum EIsShowRevoke
		{
			Yes,
			No
		}

		public enum ECanDrop
		{
			Yes,
			No
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamBadge";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamBadge.prefab";

		public UIStateBinder u_ComIsEmpty { get; private set; }

		public UIStateBinder u_ComItem_TeamBadgeUIStateBinder { get; private set; }

		public UIStateBinder u_ComIsShowRevoke { get; private set; }

		public UIStateBinder u_ComCanDrop { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		public UIEventP0 u_EventRevoke { get; private set; }

		protected UIEventHandleP0 u_EventRevokeHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamBadgeBase)(this)).u_ComIsEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEmpty")));
			((Item_TeamBadgeBase)(this)).u_ComItem_TeamBadgeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_TeamBadgeUIStateBinder")));
			((Item_TeamBadgeBase)(this)).u_ComIsShowRevoke = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsShowRevoke")));
			((Item_TeamBadgeBase)(this)).u_ComCanDrop = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCanDrop")));
			((Item_TeamBadgeBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_TeamBadgeBase)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
			((Item_TeamBadgeBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_TeamBadgeBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamBadgeBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Item_TeamBadgeBase)(this)).u_EventRevoke = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventRevoke")));
			((Item_TeamBadgeBase)(this)).u_EventRevokeHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamBadgeBase)(this)).u_EventRevoke)).Add((UIEventDelegate)(new UIEventDelegate(OnEventRevokeAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TeamBadgeBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_TeamBadgeBase)(this)).u_EventClickHandle));
			((UIEventP0)(((Item_TeamBadgeBase)(this)).u_EventRevoke)).Remove((UIEventHandleP0)(((Item_TeamBadgeBase)(this)).u_EventRevokeHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		protected virtual void OnEventRevokeAction()
		{
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_TeamBadgeBase)(this)).u_ComIsEmpty)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsShowName(EIsShowName stateEnum)
		{
			((UIStateBinder)(((Item_TeamBadgeBase)(this)).u_ComItem_TeamBadgeUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsShowRevoke(EIsShowRevoke stateEnum)
		{
			((UIStateBinder)(((Item_TeamBadgeBase)(this)).u_ComIsShowRevoke)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCanDrop(ECanDrop stateEnum)
		{
			((UIStateBinder)(((Item_TeamBadgeBase)(this)).u_ComCanDrop)).ApplyState(((int)stateEnum));
		}
	}
}
