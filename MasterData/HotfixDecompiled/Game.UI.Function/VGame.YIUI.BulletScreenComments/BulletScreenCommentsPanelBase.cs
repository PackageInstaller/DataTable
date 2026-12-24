namespace VGame.YIUI.BulletScreenComments
{
	public abstract class BulletScreenCommentsPanelBase : BasePanel
	{
		public const string PkgName = "BulletScreenComments";

		public const string ResName = "BulletScreenCommentsPanel";

		public const string ResLoadPath = "VGameUI/BulletScreenComments/Prefabs/BulletScreenCommentsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Add((-2060908889), (2060908989));

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComPanelRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BulletScreenCommentsPanelBase)(this)).u_ComPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanelRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
