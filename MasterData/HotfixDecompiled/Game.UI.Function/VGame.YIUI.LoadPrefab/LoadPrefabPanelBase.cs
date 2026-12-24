namespace VGame.YIUI.LoadPrefab
{
	public abstract class LoadPrefabPanelBase : BasePanel
	{
		public const string PkgName = "LoadPrefab";

		public const string ResName = "LoadPrefabPanel";

		public const string ResLoadPath = "VGameUI/LoadPrefab/Prefabs/LoadPrefabPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComLoadPrefabPanelUIAnimationAdapter { get; private set; }

		public ClickEventPenetration u_ComBGCloseClickEventPenetration { get; private set; }

		public RectTransform u_ComAllPopupViewParentRectTransform { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((LoadPrefabPanelBase)(this)).u_ComLoadPrefabPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLoadPrefabPanelUIAnimationAdapter")));
			((LoadPrefabPanelBase)(this)).u_ComBGCloseClickEventPenetration = (ClickEventPenetration)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ClickEventPenetration>((string)("u_ComBGCloseClickEventPenetration")));
			((LoadPrefabPanelBase)(this)).u_ComAllPopupViewParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAllPopupViewParentRectTransform")));
			((LoadPrefabPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((LoadPrefabPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((LoadPrefabPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((LoadPrefabPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((LoadPrefabPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
