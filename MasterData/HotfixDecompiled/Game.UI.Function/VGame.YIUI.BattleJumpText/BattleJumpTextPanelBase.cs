namespace VGame.YIUI.BattleJumpText
{
	public abstract class BattleJumpTextPanelBase : BasePanel
	{
		public const string PkgName = "BattleJumpText";

		public const string ResName = "BattleJumpTextPanel";

		public const string ResLoadPath = "VGameUI/BattleJumpText/Prefabs/BattleJumpTextPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public RectTransform u_ComBlockUpRectTransform { get; private set; }

		public RectTransform u_ComBlockLeftDownRectTransform { get; private set; }

		public RectTransform u_ComBlockRightDownRectTransform { get; private set; }

		public RectTransform u_ComBlockDownRectTransform { get; private set; }

		public RectTransform u_ComBlockLeftRectTransform { get; private set; }

		public RectTransform u_ComBlockRightRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleJumpTextPanelBase)(this)).u_ComBlockUpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBlockUpRectTransform")));
			((BattleJumpTextPanelBase)(this)).u_ComBlockLeftDownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBlockLeftDownRectTransform")));
			((BattleJumpTextPanelBase)(this)).u_ComBlockRightDownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBlockRightDownRectTransform")));
			((BattleJumpTextPanelBase)(this)).u_ComBlockDownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBlockDownRectTransform")));
			((BattleJumpTextPanelBase)(this)).u_ComBlockLeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBlockLeftRectTransform")));
			((BattleJumpTextPanelBase)(this)).u_ComBlockRightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBlockRightRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
