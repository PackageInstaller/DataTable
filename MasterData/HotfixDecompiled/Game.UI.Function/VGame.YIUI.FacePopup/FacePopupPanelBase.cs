namespace VGame.YIUI.FacePopup
{
	public abstract class FacePopupPanelBase : BasePanel
	{
		public const string PkgName = "FacePopup";

		public const string ResName = "FacePopupPanel";

		public const string ResLoadPath = "VGameUI/FacePopup/Prefabs/FacePopupPanel.prefab";

		public static string Process_1 = "VGameUI/FacePopup/Prefabs/DependentRes/ProcessQueue/Process_1.prefab";

		public static string Process_2 = "VGameUI/FacePopup/Prefabs/DependentRes/ProcessQueue/Process_2.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComLoginPanelRectTransform { get; private set; }

		public RectTransform u_ComPlotPanelRectTransform { get; private set; }

		public RectTransform u_ComProcess_1RectTransform { get; private set; }

		public RectTransform u_ComProcess_2RectTransform { get; private set; }

		public RectTransform u_ComQianziRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Process_1);
			lstRes.Add(Process_2);
		}

		protected sealed override void UIBind()
		{
			((FacePopupPanelBase)(this)).u_ComLoginPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoginPanelRectTransform")));
			((FacePopupPanelBase)(this)).u_ComPlotPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlotPanelRectTransform")));
			((FacePopupPanelBase)(this)).u_ComProcess_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComProcess_1RectTransform")));
			((FacePopupPanelBase)(this)).u_ComProcess_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComProcess_2RectTransform")));
			((FacePopupPanelBase)(this)).u_ComQianziRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComQianziRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
