namespace VGame.YIUI.Pad
{
	public abstract class PadPanelBase : BasePanel
	{
		public const string PkgName = "Pad";

		public const string ResName = "PadPanel";

		public const string ResLoadPath = "VGameUI/Pad/Prefabs/PadPanel.prefab";

		public static string AdPictureItem = "VGameUI/Pad/Prefabs/DependentRes/Item/AdPictureItem.prefab";

		public static string AdPictureSmallItem = "VGameUI/Pad/Prefabs/DependentRes/Item/AdPictureSmallItem.prefab";

		public static string Node_Bottom = "VGameUI/Pad/Prefabs/DependentRes/Item/Node_Bottom.prefab";

		public static string PictureItem = "VGameUI/Pad/Prefabs/DependentRes/Item/PictureItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public UIButton u_ComCloseBtnButton { get; private set; }

		public Animator u_ComPad_1023Animator { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(AdPictureItem);
			lstRes.Add(AdPictureSmallItem);
			lstRes.Add(Node_Bottom);
			lstRes.Add(PictureItem);
		}

		protected sealed override void UIBind()
		{
			((PadPanelBase)(this)).u_ComCloseBtnButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseBtnButton")));
			((PadPanelBase)(this)).u_ComPad_1023Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPad_1023Animator")));
			((PadPanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((PadPanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((PadPanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PadPanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((PadPanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
