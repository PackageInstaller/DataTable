namespace VGame.YIUI.Settings
{
	public abstract class GraphicsViewBase : BaseView
	{
		public const string PkgName = "Settings";

		public const string ResName = "GraphicsView";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/GraphicsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public YIUIPrefabSlot u_ComU_UISlot_Bottom { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public UIAnimationAdapter u_ComGraphicsViewAnimator { get; private set; }

		public DecoBottomItem u_UIDecoBottomItem { get; private set; }

		protected sealed override void UIBind()
		{
			((GraphicsViewBase)(this)).u_ComU_UISlot_Bottom = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComU_UISlot_Bottom")));
			((GraphicsViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((GraphicsViewBase)(this)).u_ComGraphicsViewAnimator = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComGraphicsViewAnimator")));
			((GraphicsViewBase)(this)).u_UIDecoBottomItem = (DecoBottomItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<DecoBottomItem>((string)("DecoBottomItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
