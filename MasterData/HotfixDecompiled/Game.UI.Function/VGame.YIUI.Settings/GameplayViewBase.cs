namespace VGame.YIUI.Settings
{
	public abstract class GameplayViewBase : BaseView
	{
		public const string PkgName = "Settings";

		public const string ResName = "GameplayView";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/GameplayView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public YIUIPrefabSlot u_ComSlot_BottomYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public DecoBottomItem u_UIDecoBottomItem { get; private set; }

		protected sealed override void UIBind()
		{
			((GameplayViewBase)(this)).u_ComSlot_BottomYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BottomYIUIPrefabSlot")));
			((GameplayViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((GameplayViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((GameplayViewBase)(this)).u_UIDecoBottomItem = (DecoBottomItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<DecoBottomItem>((string)("DecoBottomItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
