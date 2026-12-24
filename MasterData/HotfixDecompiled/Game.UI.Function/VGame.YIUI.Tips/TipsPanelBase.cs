namespace VGame.YIUI.Tips
{
	public abstract class TipsPanelBase : BasePanel
	{
		public const string PkgName = "Tips";

		public const string ResName = "TipsPanel";

		public const string ResLoadPath = "VGameUI/Tips/Prefabs/TipsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(1);

		public override EPanelLayer Layer => (EPanelLayer)(1);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public TextMeshProUGUI u_ComW_TextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRT_TipsRectTransform { get; private set; }

		public RectTransform u_ComRT_OriginRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((TipsPanelBase)(this)).u_ComW_TextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_TextTextMeshProUGUI")));
			((TipsPanelBase)(this)).u_ComRT_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TipsRectTransform")));
			((TipsPanelBase)(this)).u_ComRT_OriginRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_OriginRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
