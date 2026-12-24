namespace VGame.YIUI.ShortVideo
{
	public abstract class ShortVideoItemBase : BaseComponent
	{
		public enum EButtonstateseitching
		{
			Notfollowing,
			Followed
		}

		public const string PkgName = "ShortVideo";

		public const string ResName = "ShortVideoItem";

		public const string ResLoadPath = "VGameUI/ShortVideo/Prefabs/DependentRes/Item/ShortVideoItem.prefab";

		public RectTransform u_ComShortVideoItemRectTransform { get; private set; }

		public Animator u_ComShortVideoItemAnimator { get; private set; }

		public CanvasGroup u_ComShortVideoItemCanvasGroup { get; private set; }

		public RectTransform u_ComVideoRectTransform { get; private set; }

		public RawImage u_ComVideoRawImage { get; private set; }

		public RectTransform u_ComBottomLeftRectTransform { get; private set; }

		public Animator u_ComHeadFrameAnimator { get; private set; }

		public UIStateBinder u_ComSubUIStateBinder { get; private set; }

		public Image u_ComHeadImage { get; private set; }

		public TextMeshProUGUI u_ComFansNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComPlayNumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTagRectTransform { get; private set; }

		public RectTransform u_ComBottomRightRectTransform { get; private set; }

		public Animator u_ComItemBtnIcon_0Animator { get; private set; }

		public UIButton u_ComImageButton { get; private set; }

		public TextMeshProUGUI u_ComTxt1TextMeshProUGUI { get; private set; }

		public Animator u_ComItemBtnIcon_1Animator { get; private set; }

		public TextMeshProUGUI u_ComTxt2TextMeshProUGUI { get; private set; }

		public Animator u_ComItemBtnIcon_2Animator { get; private set; }

		public TextMeshProUGUI u_ComTxt3TextMeshProUGUI { get; private set; }

		public RectTransform u_ComDanmakuPanelRectTransform { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIDataValueString u_DataDesc { get; private set; }

		public UIEventP0 u_EventSub { get; private set; }

		protected UIEventHandleP0 u_EventSubHandle { get; private set; }

		public UIEventP0 u_EventLike { get; private set; }

		protected UIEventHandleP0 u_EventLikeHandle { get; private set; }

		public UIEventP0 u_EventCoin { get; private set; }

		protected UIEventHandleP0 u_EventCoinHandle { get; private set; }

		public UIEventP0 u_EventCollect { get; private set; }

		protected UIEventHandleP0 u_EventCollectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ShortVideoItemBase)(this)).u_ComShortVideoItemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComShortVideoItemRectTransform")));
			((ShortVideoItemBase)(this)).u_ComShortVideoItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComShortVideoItemAnimator")));
			((ShortVideoItemBase)(this)).u_ComShortVideoItemCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComShortVideoItemCanvasGroup")));
			((ShortVideoItemBase)(this)).u_ComVideoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComVideoRectTransform")));
			((ShortVideoItemBase)(this)).u_ComVideoRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComVideoRawImage")));
			((ShortVideoItemBase)(this)).u_ComBottomLeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBottomLeftRectTransform")));
			((ShortVideoItemBase)(this)).u_ComHeadFrameAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComHeadFrameAnimator")));
			((ShortVideoItemBase)(this)).u_ComSubUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSubUIStateBinder")));
			((ShortVideoItemBase)(this)).u_ComHeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHeadImage")));
			((ShortVideoItemBase)(this)).u_ComFansNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComFansNumTextMeshProUGUI")));
			((ShortVideoItemBase)(this)).u_ComPlayNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPlayNumTextMeshProUGUI")));
			((ShortVideoItemBase)(this)).u_ComTagRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTagRectTransform")));
			((ShortVideoItemBase)(this)).u_ComBottomRightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBottomRightRectTransform")));
			((ShortVideoItemBase)(this)).u_ComItemBtnIcon_0Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItemBtnIcon_0Animator")));
			((ShortVideoItemBase)(this)).u_ComImageButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImageButton")));
			((ShortVideoItemBase)(this)).u_ComTxt1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt1TextMeshProUGUI")));
			((ShortVideoItemBase)(this)).u_ComItemBtnIcon_1Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItemBtnIcon_1Animator")));
			((ShortVideoItemBase)(this)).u_ComTxt2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt2TextMeshProUGUI")));
			((ShortVideoItemBase)(this)).u_ComItemBtnIcon_2Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItemBtnIcon_2Animator")));
			((ShortVideoItemBase)(this)).u_ComTxt3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt3TextMeshProUGUI")));
			((ShortVideoItemBase)(this)).u_ComDanmakuPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDanmakuPanelRectTransform")));
			((ShortVideoItemBase)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((ShortVideoItemBase)(this)).u_DataDesc = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataDesc")));
			((ShortVideoItemBase)(this)).u_EventSub = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSub")));
			((ShortVideoItemBase)(this)).u_EventSubHandle = (UIEventHandleP0)(((UIEventP0)(((ShortVideoItemBase)(this)).u_EventSub)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSubAction))));
			((ShortVideoItemBase)(this)).u_EventLike = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLike")));
			((ShortVideoItemBase)(this)).u_EventLikeHandle = (UIEventHandleP0)(((UIEventP0)(((ShortVideoItemBase)(this)).u_EventLike)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLikeAction))));
			((ShortVideoItemBase)(this)).u_EventCoin = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCoin")));
			((ShortVideoItemBase)(this)).u_EventCoinHandle = (UIEventHandleP0)(((UIEventP0)(((ShortVideoItemBase)(this)).u_EventCoin)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCoinAction))));
			((ShortVideoItemBase)(this)).u_EventCollect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCollect")));
			((ShortVideoItemBase)(this)).u_EventCollectHandle = (UIEventHandleP0)(((UIEventP0)(((ShortVideoItemBase)(this)).u_EventCollect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCollectAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ShortVideoItemBase)(this)).u_EventSub)).Remove((UIEventHandleP0)(((ShortVideoItemBase)(this)).u_EventSubHandle));
			((UIEventP0)(((ShortVideoItemBase)(this)).u_EventLike)).Remove((UIEventHandleP0)(((ShortVideoItemBase)(this)).u_EventLikeHandle));
			((UIEventP0)(((ShortVideoItemBase)(this)).u_EventCoin)).Remove((UIEventHandleP0)(((ShortVideoItemBase)(this)).u_EventCoinHandle));
			((UIEventP0)(((ShortVideoItemBase)(this)).u_EventCollect)).Remove((UIEventHandleP0)(((ShortVideoItemBase)(this)).u_EventCollectHandle));
		}

		protected virtual void OnEventSubAction()
		{
		}

		protected virtual void OnEventLikeAction()
		{
		}

		protected virtual void OnEventCoinAction()
		{
		}

		protected virtual void OnEventCollectAction()
		{
		}

		public virtual void ApplyStateButtonstateseitching(EButtonstateseitching stateEnum)
		{
			((UIStateBinder)(((ShortVideoItemBase)(this)).u_ComSubUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
