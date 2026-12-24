namespace VGame.YIUI.CommonTips
{
	public abstract class CommonTipsPanelBase : BasePanel
	{
		public const string PkgName = "CommonTips";

		public const string ResName = "CommonTipsPanel";

		public const string ResLoadPath = "VGameUI/CommonTips/Prefabs/CommonTipsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComRT_OriginRectTransform { get; private set; }

		public RectTransform u_ComRT_TipsRectTransform { get; private set; }

		public RectTransform u_ComW_TextRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CommonTipsPanelBase)(this)).u_ComRT_OriginRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_OriginRectTransform")));
			((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TipsRectTransform")));
			((CommonTipsPanelBase)(this)).u_ComW_TextRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_TextRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
