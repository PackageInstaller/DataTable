namespace VGame.YIUI.PVPTreasureChest
{
	public abstract class RewardPopupIViewBase : BaseView
	{
		public enum ETicketState
		{
			Tickets,
			NoTickets
		}

		public const string PkgName = "PVPTreasureChest";

		public const string ResName = "RewardPopupIView";

		public const string ResLoadPath = "VGameUI/PVPTreasureChest/Prefabs/RewardPopupIView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComRewardPopupIViewUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComTicketState { get; private set; }

		public UIButton u_ComBtn_BackgroundCloseUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_Wincount_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTet_Boxlevel_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_reward_titleTextMeshProUGUI { get; private set; }

		public Image u_ComBg_PagedotImage { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_SertTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventBtnClose { get; private set; }

		protected UIEventHandleP0 u_EventBtnCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((RewardPopupIViewBase)(this)).u_ComRewardPopupIViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRewardPopupIViewUIAnimationAdapter")));
			((RewardPopupIViewBase)(this)).u_ComTicketState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTicketState")));
			((RewardPopupIViewBase)(this)).u_ComBtn_BackgroundCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BackgroundCloseUIButton")));
			((RewardPopupIViewBase)(this)).u_ComTxt_Wincount_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Wincount_TitleTextMeshProUGUI")));
			((RewardPopupIViewBase)(this)).u_ComTet_Boxlevel_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTet_Boxlevel_TitleTextMeshProUGUI")));
			((RewardPopupIViewBase)(this)).u_ComTxt_reward_titleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_reward_titleTextMeshProUGUI")));
			((RewardPopupIViewBase)(this)).u_ComBg_PagedotImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_PagedotImage")));
			((RewardPopupIViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((RewardPopupIViewBase)(this)).u_ComTxt_SertTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SertTextMeshProUGUI")));
			((RewardPopupIViewBase)(this)).u_EventBtnClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnClose")));
			((RewardPopupIViewBase)(this)).u_EventBtnCloseHandle = (UIEventHandleP0)(((UIEventP0)(((RewardPopupIViewBase)(this)).u_EventBtnClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((RewardPopupIViewBase)(this)).u_EventBtnClose)).Remove((UIEventHandleP0)(((RewardPopupIViewBase)(this)).u_EventBtnCloseHandle));
		}

		protected virtual void OnEventBtnCloseAction()
		{
		}

		public virtual void ApplyStateTicketState(ETicketState stateEnum)
		{
			((UIStateBinder)(((RewardPopupIViewBase)(this)).u_ComTicketState)).ApplyState(((int)stateEnum));
		}
	}
}
