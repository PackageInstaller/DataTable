namespace VGame.YIUI.DungeonIntro
{
	public abstract class DungeonIntroPanelBase : BasePanel
	{
		public const string PkgName = "DungeonIntro";

		public const string ResName = "DungeonIntroPanel";

		public const string ResLoadPath = "VGameUI/DungeonIntro/Prefabs/DungeonIntroPanel.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComDungeonIntroPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComDungeonBgUIAnimationAdapter_1 { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((DungeonIntroPanelBase)(this)).u_ComDungeonIntroPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDungeonIntroPanelUIAnimationAdapter")));
			((DungeonIntroPanelBase)(this)).u_ComDungeonBgUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDungeonBgUIAnimationAdapter_1")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((DungeonIntroPanelBase)(this)).u_ComDungeonBgUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((DungeonIntroPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((DungeonIntroPanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
