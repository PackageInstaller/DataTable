namespace VGame.YIUI.Settings
{
	public abstract class OtherViewBase : BaseView
	{
		public const string PkgName = "Settings";

		public const string ResName = "OtherView";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/OtherView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public DecoBottomItem u_UIDecoBottomItem { get; private set; }

		protected sealed override void UIBind()
		{
			((OtherViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((OtherViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((OtherViewBase)(this)).u_UIDecoBottomItem = (DecoBottomItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<DecoBottomItem>((string)("DecoBottomItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
