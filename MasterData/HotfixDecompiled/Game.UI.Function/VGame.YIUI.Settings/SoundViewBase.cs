namespace VGame.YIUI.Settings
{
	public abstract class SoundViewBase : BaseView
	{
		public const string PkgName = "Settings";

		public const string ResName = "SoundView";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/SoundView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public YIUIPrefabSlot u_ComSlot_BottomYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public DecoBottomItem u_UIDecoBottomItem { get; private set; }

		protected sealed override void UIBind()
		{
			((SoundViewBase)(this)).u_ComSlot_BottomYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BottomYIUIPrefabSlot")));
			((SoundViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((SoundViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((SoundViewBase)(this)).u_UIDecoBottomItem = (DecoBottomItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<DecoBottomItem>((string)("DecoBottomItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
