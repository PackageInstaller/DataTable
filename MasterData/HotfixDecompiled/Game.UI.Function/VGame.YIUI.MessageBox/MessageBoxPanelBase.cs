namespace VGame.YIUI.MessageBox
{
	public abstract class MessageBoxPanelBase : BasePanel
	{
		public const string PkgName = "MessageBox";

		public const string ResName = "MessageBoxPanel";

		public const string ResLoadPath = "VGameUI/MessageBox/Prefabs/MessageBoxPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 999;

		public override EUICategory Category => (EUICategory)(1);

		public Animator u_ComMessageBoxPanelAnimator { get; private set; }

		public UIAnimationAdapter u_ComMessageBoxPanelUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_subTitle { get; private set; }

		public UIDataValueString u_DataTxt_Tips { get; private set; }

		public UIDataValueString u_DataTxt_TipsInfo { get; private set; }

		public Btn_Common_Mid u_UILeftButton { get; private set; }

		public Btn_Common_Mid u_UIRightButton { get; private set; }

		public Btn_Common_Mid u_UIMiddleButton { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		protected sealed override void UIBind()
		{
			((MessageBoxPanelBase)(this)).u_ComMessageBoxPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComMessageBoxPanelAnimator")));
			((MessageBoxPanelBase)(this)).u_ComMessageBoxPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMessageBoxPanelUIAnimationAdapter")));
			((MessageBoxPanelBase)(this)).u_ComTxt_subTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_subTitle")));
			((MessageBoxPanelBase)(this)).u_DataTxt_Tips = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTxt_Tips")));
			((MessageBoxPanelBase)(this)).u_DataTxt_TipsInfo = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTxt_TipsInfo")));
			((MessageBoxPanelBase)(this)).u_UILeftButton = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("LeftButton")));
			((MessageBoxPanelBase)(this)).u_UIRightButton = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("RightButton")));
			((MessageBoxPanelBase)(this)).u_UIMiddleButton = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("MiddleButton")));
			((MessageBoxPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(3)
			{
				((MessageBoxPanelBase)(this)).u_UILeftButton,
				((MessageBoxPanelBase)(this)).u_UIRightButton,
				((MessageBoxPanelBase)(this)).u_UIMiddleButton
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
