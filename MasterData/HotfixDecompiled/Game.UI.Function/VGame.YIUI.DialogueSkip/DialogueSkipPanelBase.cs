namespace VGame.YIUI.DialogueSkip
{
	public abstract class DialogueSkipPanelBase : BasePanel
	{
		public const string PkgName = "DialogueSkip";

		public const string ResName = "DialogueSkipPanel";

		public const string ResLoadPath = "VGameUI/DialogueSkip/Prefabs/DialogueSkipPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Xor((2107430259), (2107430211));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 50;

		public Animator u_ComButtonAnimator { get; private set; }

		public RectTransform u_ComUI_Button_dianji_EffectRectTransform { get; private set; }

		public RectTransform u_ComFuncBtnsTransform { get; private set; }

		public RectTransform u_ComShowBtnRectTransform { get; private set; }

		public UIEventP0 u_EventClickSkipButton { get; private set; }

		protected UIEventHandleP0 u_EventClickSkipButtonHandle { get; private set; }

		public UIEventP0 u_EventClickAutoButton { get; private set; }

		protected UIEventHandleP0 u_EventClickAutoButtonHandle { get; private set; }

		public UIEventP0 u_EventClickHideUiButton { get; private set; }

		protected UIEventHandleP0 u_EventClickHideUiButtonHandle { get; private set; }

		public UIEventP0 u_EventClickLogButton { get; private set; }

		protected UIEventHandleP0 u_EventClickLogButtonHandle { get; private set; }

		public UIEventP0 u_EventClickShowUiButton { get; private set; }

		protected UIEventHandleP0 u_EventClickShowUiButtonHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DialogueSkipPanelBase)(this)).u_ComButtonAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComButtonAnimator")));
			((DialogueSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_Button_dianji_EffectRectTransform")));
			((DialogueSkipPanelBase)(this)).u_ComFuncBtnsTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFuncBtnsTransform")));
			((DialogueSkipPanelBase)(this)).u_ComShowBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComShowBtnRectTransform")));
			((DialogueSkipPanelBase)(this)).u_EventClickSkipButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSkipButton")));
			((DialogueSkipPanelBase)(this)).u_EventClickSkipButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickSkipButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSkipButtonAction))));
			((DialogueSkipPanelBase)(this)).u_EventClickAutoButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickAutoButton")));
			((DialogueSkipPanelBase)(this)).u_EventClickAutoButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickAutoButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAutoButtonAction))));
			((DialogueSkipPanelBase)(this)).u_EventClickHideUiButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickHideUiButton")));
			((DialogueSkipPanelBase)(this)).u_EventClickHideUiButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickHideUiButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickHideUiButtonAction))));
			((DialogueSkipPanelBase)(this)).u_EventClickLogButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickLogButton")));
			((DialogueSkipPanelBase)(this)).u_EventClickLogButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickLogButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickLogButtonAction))));
			((DialogueSkipPanelBase)(this)).u_EventClickShowUiButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickShowUiButton")));
			((DialogueSkipPanelBase)(this)).u_EventClickShowUiButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickShowUiButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickShowUiButtonAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickSkipButton)).Remove((UIEventHandleP0)(((DialogueSkipPanelBase)(this)).u_EventClickSkipButtonHandle));
			((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickAutoButton)).Remove((UIEventHandleP0)(((DialogueSkipPanelBase)(this)).u_EventClickAutoButtonHandle));
			((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickHideUiButton)).Remove((UIEventHandleP0)(((DialogueSkipPanelBase)(this)).u_EventClickHideUiButtonHandle));
			((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickLogButton)).Remove((UIEventHandleP0)(((DialogueSkipPanelBase)(this)).u_EventClickLogButtonHandle));
			((UIEventP0)(((DialogueSkipPanelBase)(this)).u_EventClickShowUiButton)).Remove((UIEventHandleP0)(((DialogueSkipPanelBase)(this)).u_EventClickShowUiButtonHandle));
		}

		protected virtual void OnEventClickSkipButtonAction()
		{
		}

		protected virtual void OnEventClickAutoButtonAction()
		{
		}

		protected virtual void OnEventClickHideUiButtonAction()
		{
		}

		protected virtual void OnEventClickLogButtonAction()
		{
		}

		protected virtual void OnEventClickShowUiButtonAction()
		{
		}
	}
}
