namespace VGame.YIUI.Bag
{
	public abstract class BagUIViewBase : BaseView
	{
		public const string PkgName = "Bag";

		public const string ResName = "BagUIView";

		public const string ResLoadPath = "VGameUI/Bag/Prefabs/BagUIView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComU_BagTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((BagUIViewBase)(this)).u_ComU_BagTransform = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComU_BagTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
