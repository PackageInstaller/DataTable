namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolStreamerViewBase : BaseView
	{
		public enum EAcceptMessage
		{
			Normal,
			Gray
		}

		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolStreamerView";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/MyIdolStreamerView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)(1);

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public RectTransform u_ComStreamerperksRectTransform { get; private set; }

		public UIStateBinder u_ComAcceptMessage { get; private set; }

		public Image u_ComImg_CharacterImage { get; private set; }

		public TextMeshProUGUI u_ComStreamerNameTexTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComSupporTicketTex { get; private set; }

		public TextMeshProUGUI u_ComSupporTicketNumText { get; private set; }

		public RectTransform u_ComHaveMessageRectTransform { get; private set; }

		public RectTransform u_ComMessageListRectTransform { get; private set; }

		public RectTransform u_ComImg_ExclamationRectTransform { get; private set; }

		public RectTransform u_ComNoMessageRectTransform { get; private set; }

		public TextMeshProUGUI u_ComNoMessageTipText { get; private set; }

		public RawImage u_ComMyIdolShadowRawImage_1 { get; private set; }

		public RawImage u_ComMyIdolSketchImgRawImage_1 { get; private set; }

		public Button u_ComAcceptMessageBtnButton { get; private set; }

		public TextMeshProUGUI u_ComAcceptText { get; private set; }

		public RectTransform u_ComTips_AcceptMessageRectTransform { get; private set; }

		public TextMeshProUGUI u_ComAcceptTispTxtTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickMoreBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickMoreBtnHandle { get; private set; }

		public UIEventP0 u_EventClickStreamerTips { get; private set; }

		protected UIEventHandleP0 u_EventClickStreamerTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolStreamerViewBase)(this)).u_ComStreamerperksRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStreamerperksRectTransform")));
			((MyIdolStreamerViewBase)(this)).u_ComAcceptMessage = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComAcceptMessage")));
			((MyIdolStreamerViewBase)(this)).u_ComImg_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharacterImage")));
			((MyIdolStreamerViewBase)(this)).u_ComStreamerNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStreamerNameTexTextMeshProUGUI")));
			((MyIdolStreamerViewBase)(this)).u_ComSupporTicketTex = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSupporTicketTex")));
			((MyIdolStreamerViewBase)(this)).u_ComSupporTicketNumText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSupporTicketNumText")));
			((MyIdolStreamerViewBase)(this)).u_ComHaveMessageRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHaveMessageRectTransform")));
			((MyIdolStreamerViewBase)(this)).u_ComMessageListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMessageListRectTransform")));
			((MyIdolStreamerViewBase)(this)).u_ComImg_ExclamationRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_ExclamationRectTransform")));
			((MyIdolStreamerViewBase)(this)).u_ComNoMessageRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNoMessageRectTransform")));
			((MyIdolStreamerViewBase)(this)).u_ComNoMessageTipText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNoMessageTipText")));
			((MyIdolStreamerViewBase)(this)).u_ComMyIdolShadowRawImage_1 = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComMyIdolShadowRawImage_1")));
			((MyIdolStreamerViewBase)(this)).u_ComMyIdolSketchImgRawImage_1 = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComMyIdolSketchImgRawImage_1")));
			((MyIdolStreamerViewBase)(this)).u_ComAcceptMessageBtnButton = (Button)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Button>((string)("u_ComAcceptMessageBtnButton")));
			((MyIdolStreamerViewBase)(this)).u_ComAcceptText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAcceptText")));
			((MyIdolStreamerViewBase)(this)).u_ComTips_AcceptMessageRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_AcceptMessageRectTransform")));
			((MyIdolStreamerViewBase)(this)).u_ComAcceptTispTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAcceptTispTxtTextMeshProUGUI")));
			((MyIdolStreamerViewBase)(this)).u_EventClickMoreBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickMoreBtn")));
			((MyIdolStreamerViewBase)(this)).u_EventClickMoreBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolStreamerViewBase)(this)).u_EventClickMoreBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickMoreBtnAction))));
			((MyIdolStreamerViewBase)(this)).u_EventClickStreamerTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickStreamerTips")));
			((MyIdolStreamerViewBase)(this)).u_EventClickStreamerTipsHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolStreamerViewBase)(this)).u_EventClickStreamerTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickStreamerTipsAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolStreamerViewBase)(this)).u_EventClickMoreBtn)).Remove((UIEventHandleP0)(((MyIdolStreamerViewBase)(this)).u_EventClickMoreBtnHandle));
			((UIEventP0)(((MyIdolStreamerViewBase)(this)).u_EventClickStreamerTips)).Remove((UIEventHandleP0)(((MyIdolStreamerViewBase)(this)).u_EventClickStreamerTipsHandle));
		}

		protected virtual void OnEventClickMoreBtnAction()
		{
		}

		protected virtual void OnEventClickStreamerTipsAction()
		{
		}

		public virtual void ApplyStateAcceptMessage(EAcceptMessage stateEnum)
		{
			((UIStateBinder)(((MyIdolStreamerViewBase)(this)).u_ComAcceptMessage)).ApplyState(((int)stateEnum));
		}
	}
}
