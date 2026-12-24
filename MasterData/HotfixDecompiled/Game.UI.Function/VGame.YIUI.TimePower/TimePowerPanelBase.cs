namespace VGame.YIUI.TimePower
{
	public abstract class TimePowerPanelBase : BasePanel
	{
		public const string PkgName = "TimePower";

		public const string ResName = "TimePowerPanel";

		public const string ResLoadPath = "VGameUI/TimePower/Prefabs/TimePowerPanel.prefab";

		public static string TimePowerItem = "VGameUI/TimePower/Prefabs/DependentRes/Items/TimePowerItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComW_LabelRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTextLimitNumTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_closeUIButton { get; private set; }

		public commonCircleDecoBg u_UICommonCircleDecoBg { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(TimePowerItem);
		}

		protected sealed override void UIBind()
		{
			((TimePowerPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((TimePowerPanelBase)(this)).u_ComW_LabelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_LabelRectTransform")));
			((TimePowerPanelBase)(this)).u_ComTextLimitNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextLimitNumTextMeshProUGUI")));
			((TimePowerPanelBase)(this)).u_ComBtn_closeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_closeUIButton")));
			((TimePowerPanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((TimePowerPanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((TimePowerPanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((TimePowerPanelBase)(this)).u_UICommonCircleDecoBg = (commonCircleDecoBg)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<commonCircleDecoBg>((string)("commonCircleDecoBg")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TimePowerPanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((TimePowerPanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
