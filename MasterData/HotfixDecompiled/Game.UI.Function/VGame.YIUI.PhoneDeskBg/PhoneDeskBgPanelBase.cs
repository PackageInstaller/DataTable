namespace VGame.YIUI.PhoneDeskBg
{
	public abstract class PhoneDeskBgPanelBase : BasePanel
	{
		public const string PkgName = "PhoneDeskBg";

		public const string ResName = "PhoneDeskBgPanel";

		public const string ResLoadPath = "VGameUI/PhoneDeskBg/Prefabs/PhoneDeskBgPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)5;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComPanelAnimator { get; private set; }

		public Animator u_ComPanelAnimator_1 { get; private set; }

		public Animator u_ComPhoneDeskBgAnimator { get; private set; }

		public RectTransform u_ComPanelRectTransform { get; private set; }

		public RectTransform u_ComPanelRectTransform_1 { get; private set; }

		public Canvas u_ComPanelCanvas { get; private set; }

		public UIDataValueFloat u_DataBRightBeforeTime { get; private set; }

		public UIDataValueFloat u_DataChangeSortTime { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((PhoneDeskBgPanelBase)(this)).u_ComPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanelAnimator")));
			((PhoneDeskBgPanelBase)(this)).u_ComPanelAnimator_1 = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanelAnimator_1")));
			((PhoneDeskBgPanelBase)(this)).u_ComPhoneDeskBgAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPhoneDeskBgAnimator")));
			((PhoneDeskBgPanelBase)(this)).u_ComPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanelRectTransform")));
			((PhoneDeskBgPanelBase)(this)).u_ComPanelRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanelRectTransform_1")));
			((PhoneDeskBgPanelBase)(this)).u_ComPanelCanvas = (Canvas)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Canvas>((string)("u_ComPanelCanvas")));
			((PhoneDeskBgPanelBase)(this)).u_DataBRightBeforeTime = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataBRightBeforeTime")));
			((PhoneDeskBgPanelBase)(this)).u_DataChangeSortTime = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataChangeSortTime")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
