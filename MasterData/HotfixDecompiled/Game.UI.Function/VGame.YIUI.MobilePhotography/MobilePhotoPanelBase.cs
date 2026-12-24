namespace VGame.YIUI.MobilePhotography
{
	public abstract class MobilePhotoPanelBase : BasePanel
	{
		public const string PkgName = "MobilePhotography";

		public const string ResName = "MobilePhotoPanel";

		public const string ResLoadPath = "VGameUI/MobilePhotography/Prefabs/MobilePhotoPanel.prefab";

		public static string Item_Multiple = "VGameUI/MobilePhotography/Prefabs/DependentRes/Item_Multiple.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => -1;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComMobilePhotographyPanelAnimator { get; private set; }

		public UIEventP0 u_EventOnRecordClick { get; private set; }

		protected UIEventHandleP0 u_EventOnRecordClickHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Multiple);
		}

		protected sealed override void UIBind()
		{
			((MobilePhotoPanelBase)(this)).u_ComMobilePhotographyPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComMobilePhotographyPanelAnimator")));
			((MobilePhotoPanelBase)(this)).u_EventOnRecordClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnRecordClick")));
			((MobilePhotoPanelBase)(this)).u_EventOnRecordClickHandle = (UIEventHandleP0)(((UIEventP0)(((MobilePhotoPanelBase)(this)).u_EventOnRecordClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnRecordClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MobilePhotoPanelBase)(this)).u_EventOnRecordClick)).Remove((UIEventHandleP0)(((MobilePhotoPanelBase)(this)).u_EventOnRecordClickHandle));
		}

		protected virtual void OnEventOnRecordClickAction()
		{
		}
	}
}
