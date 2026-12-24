namespace VGame.YIUI.LuckyMoment
{
	public abstract class LuckyMomentPanelBase : BasePanel
	{
		public const string PkgName = "LuckyMoment";

		public const string ResName = "LuckyMomentPanel";

		public const string ResLoadPath = "VGameUI/LuckyMoment/Prefabs/LuckyMomentPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 101;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComAniPanelAnimator { get; private set; }

		public UIButton u_ComButton0UIButton { get; private set; }

		public UIButton u_ComButton1UIButton { get; private set; }

		public UIButton u_ComButton3UIButton { get; private set; }

		public Animator u_ComTinyLuckyMomentAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UIDataValueString u_DataTxtContent { get; private set; }

		public UIDataValueString u_DataBtn1 { get; private set; }

		public UIDataValueString u_DataBtn2 { get; private set; }

		public UIDataValueString u_DataBtn3 { get; private set; }

		public UIDataValueInt u_DataStatus { get; private set; }

		public UIEventP1<int> u_EventBtn { get; private set; }

		protected UIEventHandleP1<int> u_EventBtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((LuckyMomentPanelBase)(this)).u_ComAniPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComAniPanelAnimator")));
			((LuckyMomentPanelBase)(this)).u_ComButton0UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton0UIButton")));
			((LuckyMomentPanelBase)(this)).u_ComButton1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton1UIButton")));
			((LuckyMomentPanelBase)(this)).u_ComButton3UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton3UIButton")));
			((LuckyMomentPanelBase)(this)).u_ComTinyLuckyMomentAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTinyLuckyMomentAnimator")));
			((LuckyMomentPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((LuckyMomentPanelBase)(this)).u_DataTxtContent = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTxtContent")));
			((LuckyMomentPanelBase)(this)).u_DataBtn1 = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataBtn1")));
			((LuckyMomentPanelBase)(this)).u_DataBtn2 = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataBtn2")));
			((LuckyMomentPanelBase)(this)).u_DataBtn3 = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataBtn3")));
			((LuckyMomentPanelBase)(this)).u_DataStatus = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataStatus")));
			((LuckyMomentPanelBase)(this)).u_EventBtn = (UIEventP1<int>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<int>>((string)("u_EventBtn")));
			((LuckyMomentPanelBase)(this)).u_EventBtnHandle = (UIEventHandleP1<int>)(((UIEventP1<int>)(((LuckyMomentPanelBase)(this)).u_EventBtn)).Add((UIEventDelegate<int>)(new UIEventDelegate<int>(OnEventBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP1<int>)(((LuckyMomentPanelBase)(this)).u_EventBtn)).Remove((UIEventHandleP1<int>)(((LuckyMomentPanelBase)(this)).u_EventBtnHandle));
		}

		protected virtual void OnEventBtnAction(int p1)
		{
		}
	}
}
