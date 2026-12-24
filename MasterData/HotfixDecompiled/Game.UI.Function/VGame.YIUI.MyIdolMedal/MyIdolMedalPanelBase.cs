namespace VGame.YIUI.MyIdolMedal
{
	public abstract class MyIdolMedalPanelBase : BasePanel
	{
		public enum EMedalLocation
		{
			HaveIdol,
			NoHaveIdol
		}

		public const string PkgName = "MyIdolMedal";

		public const string ResName = "MyIdolMedalPanel";

		public const string ResLoadPath = "VGameUI/MyIdolMedal/Prefabs/MyIdolMedalPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComMyIdolMedalPanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComMedalContentUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComTipBtnRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComNoHaveTexTextMeshProUGUI { get; private set; }

		public Btn_Common_Mid u_UICancelBtn { get; private set; }

		public Btn_Common_Mid u_UIConfirmBtn { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		public UIEventP0 u_EventClickTips { get; private set; }

		protected UIEventHandleP0 u_EventClickTipsHandle { get; private set; }

		public UIEventP0 u_EventClickCancel { get; private set; }

		protected UIEventHandleP0 u_EventClickCancelHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((MyIdolMedalPanelBase)(this)).u_ComMyIdolMedalPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMyIdolMedalPanelUIAnimationAdapter")));
			((MyIdolMedalPanelBase)(this)).u_ComMedalContentUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMedalContentUIStateBinder")));
			((MyIdolMedalPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((MyIdolMedalPanelBase)(this)).u_ComUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((MyIdolMedalPanelBase)(this)).u_ComTipBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipBtnRectTransform")));
			((MyIdolMedalPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((MyIdolMedalPanelBase)(this)).u_ComNoHaveTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNoHaveTexTextMeshProUGUI")));
			((MyIdolMedalPanelBase)(this)).u_EventClickTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTips")));
			((MyIdolMedalPanelBase)(this)).u_EventClickTipsHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolMedalPanelBase)(this)).u_EventClickTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTipsAction))));
			((MyIdolMedalPanelBase)(this)).u_EventClickCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCancel")));
			((MyIdolMedalPanelBase)(this)).u_EventClickCancelHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolMedalPanelBase)(this)).u_EventClickCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCancelAction))));
			((MyIdolMedalPanelBase)(this)).u_UICancelBtn = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("cancelBtn")));
			((MyIdolMedalPanelBase)(this)).u_UIConfirmBtn = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("confirmBtn")));
			((MyIdolMedalPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((MyIdolMedalPanelBase)(this)).u_UICancelBtn,
				((MyIdolMedalPanelBase)(this)).u_UIConfirmBtn
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolMedalPanelBase)(this)).u_EventClickTips)).Remove((UIEventHandleP0)(((MyIdolMedalPanelBase)(this)).u_EventClickTipsHandle));
			((UIEventP0)(((MyIdolMedalPanelBase)(this)).u_EventClickCancel)).Remove((UIEventHandleP0)(((MyIdolMedalPanelBase)(this)).u_EventClickCancelHandle));
		}

		protected virtual void OnEventClickTipsAction()
		{
		}

		protected virtual void OnEventClickCancelAction()
		{
		}

		public virtual void ApplyStateMedalLocation(EMedalLocation stateEnum)
		{
			((UIStateBinder)(((MyIdolMedalPanelBase)(this)).u_ComMedalContentUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
