namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class RoleItemBase : BaseComponent
	{
		public enum ELocked
		{
			Delegate,
			Locked
		}

		public enum ESwitchingStatus
		{
			Normal,
			Select,
			Gray
		}

		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "RoleItem";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/RoleItem.prefab";

		public UIStateBinder u_ComStateState { get; private set; }

		public UIStateBinder u_ComStateSelect { get; private set; }

		public UIAnimationAdapter u_ComRoleItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComBg_NormalRectTransform { get; private set; }

		public RectTransform u_ComImg_SelectRectTransform { get; private set; }

		public RawImage u_ComNormalIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComShow_StarRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_StarsYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SpecialityYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SkillRatingYIUIMatchUIElementSlot { get; private set; }

		public UIButton u_ComRoleItemButton { get; private set; }

		public Image u_ComIcon_StatusImage { get; private set; }

		public RectTransform u_ComNode_LockStatusRectTransform { get; private set; }

		public Image u_ComImg_TeamLeaderImage { get; private set; }

		public RectTransform u_ComImg_MarkRectTransform { get; private set; }

		public RectTransform u_ComBtn_RedRectTransform { get; private set; }

		public RectTransform u_ComMarkItemRectTransform { get; private set; }

		public Animator u_ComMarkItemAnimator { get; private set; }

		public Btn_Common_Small u_UIBtn_Detail { get; private set; }

		public UIEventP0 u_EventCreatAvatar { get; private set; }

		protected UIEventHandleP0 u_EventCreatAvatarHandle { get; private set; }

		public UIEventP0 u_EventBtnDeatail { get; private set; }

		protected UIEventHandleP0 u_EventBtnDeatailHandle { get; private set; }

		public UIEventP0 u_EventBtnRed { get; private set; }

		protected UIEventHandleP0 u_EventBtnRedHandle { get; private set; }

		public UIEventP0 u_EventShowLeaderStatus { get; private set; }

		protected UIEventHandleP0 u_EventShowLeaderStatusHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((RoleItemBase)(this)).u_ComStateState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStateState")));
			((RoleItemBase)(this)).u_ComStateSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStateSelect")));
			((RoleItemBase)(this)).u_ComRoleItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRoleItemUIAnimationAdapter")));
			((RoleItemBase)(this)).u_ComBg_NormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_NormalRectTransform")));
			((RoleItemBase)(this)).u_ComImg_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectRectTransform")));
			((RoleItemBase)(this)).u_ComNormalIconImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComNormalIconImage")));
			((RoleItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((RoleItemBase)(this)).u_ComShow_StarRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComShow_StarRectTransform")));
			((RoleItemBase)(this)).u_ComSlot_StarsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_StarsYIUIMatchUIElementSlot")));
			((RoleItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((RoleItemBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SpecialityYIUIMatchUIElementSlot")));
			((RoleItemBase)(this)).u_ComSlot_SkillRatingYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SkillRatingYIUIMatchUIElementSlot")));
			((RoleItemBase)(this)).u_ComRoleItemButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComRoleItemButton")));
			((RoleItemBase)(this)).u_ComIcon_StatusImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_StatusImage")));
			((RoleItemBase)(this)).u_ComNode_LockStatusRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_LockStatusRectTransform")));
			((RoleItemBase)(this)).u_ComImg_TeamLeaderImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TeamLeaderImage")));
			((RoleItemBase)(this)).u_ComImg_MarkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_MarkRectTransform")));
			((RoleItemBase)(this)).u_ComBtn_RedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_RedRectTransform")));
			((RoleItemBase)(this)).u_ComMarkItemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMarkItemRectTransform")));
			((RoleItemBase)(this)).u_ComMarkItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComMarkItemAnimator")));
			((RoleItemBase)(this)).u_EventCreatAvatar = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCreatAvatar")));
			((RoleItemBase)(this)).u_EventCreatAvatarHandle = (UIEventHandleP0)(((UIEventP0)(((RoleItemBase)(this)).u_EventCreatAvatar)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCreatAvatarAction))));
			((RoleItemBase)(this)).u_EventBtnDeatail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnDeatail")));
			((RoleItemBase)(this)).u_EventBtnDeatailHandle = (UIEventHandleP0)(((UIEventP0)(((RoleItemBase)(this)).u_EventBtnDeatail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnDeatailAction))));
			((RoleItemBase)(this)).u_EventBtnRed = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnRed")));
			((RoleItemBase)(this)).u_EventBtnRedHandle = (UIEventHandleP0)(((UIEventP0)(((RoleItemBase)(this)).u_EventBtnRed)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnRedAction))));
			((RoleItemBase)(this)).u_EventShowLeaderStatus = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventShowLeaderStatus")));
			((RoleItemBase)(this)).u_EventShowLeaderStatusHandle = (UIEventHandleP0)(((UIEventP0)(((RoleItemBase)(this)).u_EventShowLeaderStatus)).Add((UIEventDelegate)(new UIEventDelegate(OnEventShowLeaderStatusAction))));
			((RoleItemBase)(this)).u_UIBtn_Detail = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Detail")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((RoleItemBase)(this)).u_EventCreatAvatar)).Remove((UIEventHandleP0)(((RoleItemBase)(this)).u_EventCreatAvatarHandle));
			((UIEventP0)(((RoleItemBase)(this)).u_EventBtnDeatail)).Remove((UIEventHandleP0)(((RoleItemBase)(this)).u_EventBtnDeatailHandle));
			((UIEventP0)(((RoleItemBase)(this)).u_EventBtnRed)).Remove((UIEventHandleP0)(((RoleItemBase)(this)).u_EventBtnRedHandle));
			((UIEventP0)(((RoleItemBase)(this)).u_EventShowLeaderStatus)).Remove((UIEventHandleP0)(((RoleItemBase)(this)).u_EventShowLeaderStatusHandle));
		}

		protected virtual void OnEventCreatAvatarAction()
		{
		}

		protected virtual void OnEventBtnDeatailAction()
		{
		}

		protected virtual void OnEventBtnRedAction()
		{
		}

		protected virtual void OnEventShowLeaderStatusAction()
		{
		}

		public virtual void ApplyStateLocked(ELocked stateEnum)
		{
			((UIStateBinder)(((RoleItemBase)(this)).u_ComStateState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSwitchingStatus(ESwitchingStatus stateEnum)
		{
			((UIStateBinder)(((RoleItemBase)(this)).u_ComStateSelect)).ApplyState(((int)stateEnum));
		}
	}
}
