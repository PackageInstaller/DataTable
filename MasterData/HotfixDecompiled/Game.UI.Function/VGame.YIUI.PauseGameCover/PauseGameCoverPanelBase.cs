namespace VGame.YIUI.PauseGameCover
{
	public abstract class PauseGameCoverPanelBase : BasePanel
	{
		public const string PkgName = "PauseGameCover";

		public const string ResName = "PauseGameCoverPanel";

		public const string ResLoadPath = "VGameUI/PauseGameCover/Prefabs/PauseGameCoverPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 10000;

		protected override float CachePanelTime => -649406715;

		public Image u_ComCoverImage { get; private set; }

		protected sealed override void UIBind()
		{
			((PauseGameCoverPanelBase)(this)).u_ComCoverImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCoverImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
