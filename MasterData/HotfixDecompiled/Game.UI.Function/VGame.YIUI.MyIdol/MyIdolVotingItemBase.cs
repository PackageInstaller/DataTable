namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolVotingItemBase : BaseComponent
	{
		public enum EColor
		{
			Enough,
			NotEnough
		}

		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolVotingItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolVotingItem.prefab";

		public UIStateBinder u_ComMyIdolVotingItemUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComMyIdolVotingItemUIAnimationAdapter { get; private set; }

		public Animator u_ComClickAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectBgRectTransform { get; private set; }

		public RectTransform u_ComBGRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTicketNumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_ItemIconImage { get; private set; }

		public UIEventP0 u_EventClickSelectVoting { get; private set; }

		protected UIEventHandleP0 u_EventClickSelectVotingHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolVotingItemBase)(this)).u_ComMyIdolVotingItemUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMyIdolVotingItemUIStateBinder")));
			((MyIdolVotingItemBase)(this)).u_ComMyIdolVotingItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMyIdolVotingItemUIAnimationAdapter")));
			((MyIdolVotingItemBase)(this)).u_ComClickAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComClickAnimator")));
			((MyIdolVotingItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((MyIdolVotingItemBase)(this)).u_ComSelectBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectBgRectTransform")));
			((MyIdolVotingItemBase)(this)).u_ComBGRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBGRectTransform")));
			((MyIdolVotingItemBase)(this)).u_ComTicketNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTicketNumTextMeshProUGUI")));
			((MyIdolVotingItemBase)(this)).u_ComImg_ItemIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemIconImage")));
			((MyIdolVotingItemBase)(this)).u_EventClickSelectVoting = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSelectVoting")));
			((MyIdolVotingItemBase)(this)).u_EventClickSelectVotingHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolVotingItemBase)(this)).u_EventClickSelectVoting)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSelectVotingAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolVotingItemBase)(this)).u_EventClickSelectVoting)).Remove((UIEventHandleP0)(((MyIdolVotingItemBase)(this)).u_EventClickSelectVotingHandle));
		}

		protected virtual void OnEventClickSelectVotingAction()
		{
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((MyIdolVotingItemBase)(this)).u_ComMyIdolVotingItemUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
