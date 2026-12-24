namespace VGame.YIUI.CommonSkip
{
	public abstract class CommonSkipPanelBase : BasePanel
	{
		public const string PkgName = "CommonSkip";

		public const string ResName = "CommonSkipPanel";

		public const string ResLoadPath = "VGameUI/CommonSkip/Prefabs/CommonSkipPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Xor((-2097817526), (-2097817525));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComScreenBtnRectTransform { get; private set; }

		public RectTransform u_ComClickSkip_ScreenBtnRectTransform { get; private set; }

		public RectTransform u_ComLogBtnRectTransform { get; private set; }

		public Animator u_ComLogBtnAnimator { get; private set; }

		public RectTransform u_ComTopRightRectTransform { get; private set; }

		public Animator u_ComSkipBtnAnimator { get; private set; }

		public RectTransform u_ComUI_Button_dianji_EffectRectTransform { get; private set; }

		public TextMeshProUGUI u_ComRef_TextTMP_testTextMeshProUGUI { get; private set; }

		public Animator u_ComAutoBtnAnimator { get; private set; }

		public TextMeshProUGUI u_ComAutoBtnTextTMPTextMeshProUGUI { get; private set; }

		public Image u_ComAutoBtnAnjianImage { get; private set; }

		public Animator u_ComHideUiBtnAnimator { get; private set; }

		public UIEventP0 u_EventClickSkipBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickSkipBtnHandle { get; private set; }

		public UIEventP0 u_EventClikScreenBtn { get; private set; }

		protected UIEventHandleP0 u_EventClikScreenBtnHandle { get; private set; }

		public UIEventP0 u_EventClickAutoBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickAutoBtnHandle { get; private set; }

		public UIEventP0 u_EventClickLogBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickLogBtnHandle { get; private set; }

		public UIEventP0 u_EventClickHideUIBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickHideUIBtnHandle { get; private set; }

		public UIEventP0 u_EventClikSkipScreenBtn { get; private set; }

		protected UIEventHandleP0 u_EventClikSkipScreenBtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CommonSkipPanelBase)(this)).u_ComScreenBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComScreenBtnRectTransform")));
			((CommonSkipPanelBase)(this)).u_ComClickSkip_ScreenBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickSkip_ScreenBtnRectTransform")));
			((CommonSkipPanelBase)(this)).u_ComLogBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLogBtnRectTransform")));
			((CommonSkipPanelBase)(this)).u_ComLogBtnAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComLogBtnAnimator")));
			((CommonSkipPanelBase)(this)).u_ComTopRightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTopRightRectTransform")));
			((CommonSkipPanelBase)(this)).u_ComSkipBtnAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSkipBtnAnimator")));
			((CommonSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_Button_dianji_EffectRectTransform")));
			((CommonSkipPanelBase)(this)).u_ComRef_TextTMP_testTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRef_TextTMP_testTextMeshProUGUI")));
			((CommonSkipPanelBase)(this)).u_ComAutoBtnAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComAutoBtnAnimator")));
			((CommonSkipPanelBase)(this)).u_ComAutoBtnTextTMPTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAutoBtnTextTMPTextMeshProUGUI")));
			((CommonSkipPanelBase)(this)).u_ComAutoBtnAnjianImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComAutoBtnAnjianImage")));
			((CommonSkipPanelBase)(this)).u_ComHideUiBtnAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComHideUiBtnAnimator")));
			((CommonSkipPanelBase)(this)).u_EventClickSkipBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSkipBtn")));
			((CommonSkipPanelBase)(this)).u_EventClickSkipBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickSkipBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSkipBtnAction))));
			((CommonSkipPanelBase)(this)).u_EventClikScreenBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClikScreenBtn")));
			((CommonSkipPanelBase)(this)).u_EventClikScreenBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClikScreenBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClikScreenBtnAction))));
			((CommonSkipPanelBase)(this)).u_EventClickAutoBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickAutoBtn")));
			((CommonSkipPanelBase)(this)).u_EventClickAutoBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickAutoBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAutoBtnAction))));
			((CommonSkipPanelBase)(this)).u_EventClickLogBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickLogBtn")));
			((CommonSkipPanelBase)(this)).u_EventClickLogBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickLogBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickLogBtnAction))));
			((CommonSkipPanelBase)(this)).u_EventClickHideUIBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickHideUIBtn")));
			((CommonSkipPanelBase)(this)).u_EventClickHideUIBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickHideUIBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickHideUIBtnAction))));
			((CommonSkipPanelBase)(this)).u_EventClikSkipScreenBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClikSkipScreenBtn")));
			((CommonSkipPanelBase)(this)).u_EventClikSkipScreenBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClikSkipScreenBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClikSkipScreenBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickSkipBtn)).Remove((UIEventHandleP0)(((CommonSkipPanelBase)(this)).u_EventClickSkipBtnHandle));
			((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClikScreenBtn)).Remove((UIEventHandleP0)(((CommonSkipPanelBase)(this)).u_EventClikScreenBtnHandle));
			((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickAutoBtn)).Remove((UIEventHandleP0)(((CommonSkipPanelBase)(this)).u_EventClickAutoBtnHandle));
			((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickLogBtn)).Remove((UIEventHandleP0)(((CommonSkipPanelBase)(this)).u_EventClickLogBtnHandle));
			((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClickHideUIBtn)).Remove((UIEventHandleP0)(((CommonSkipPanelBase)(this)).u_EventClickHideUIBtnHandle));
			((UIEventP0)(((CommonSkipPanelBase)(this)).u_EventClikSkipScreenBtn)).Remove((UIEventHandleP0)(((CommonSkipPanelBase)(this)).u_EventClikSkipScreenBtnHandle));
		}

		protected virtual void OnEventClickSkipBtnAction()
		{
		}

		protected virtual void OnEventClikScreenBtnAction()
		{
		}

		protected virtual void OnEventClickAutoBtnAction()
		{
		}

		protected virtual void OnEventClickLogBtnAction()
		{
		}

		protected virtual void OnEventClickHideUIBtnAction()
		{
		}

		protected virtual void OnEventClikSkipScreenBtnAction()
		{
		}
	}
}
