namespace VGame.YIUI.CommonTips_Small
{
	public abstract class CommonTips_SmallPanelBase : BasePanel
	{
		public const string PkgName = "CommonTips_Small";

		public const string ResName = "CommonTips_SmallPanel";

		public const string ResLoadPath = "VGameUI/CommonTips_Small/Prefabs/CommonTips_SmallPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComRT_OriginRectTransform { get; private set; }

		public RectTransform u_ComRT_TipsRectTransform { get; private set; }

		public RectTransform u_ComW_TextRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CommonTips_SmallPanelBase)(this)).u_ComRT_OriginRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_OriginRectTransform")));
			((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TipsRectTransform")));
			((CommonTips_SmallPanelBase)(this)).u_ComW_TextRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_TextRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
