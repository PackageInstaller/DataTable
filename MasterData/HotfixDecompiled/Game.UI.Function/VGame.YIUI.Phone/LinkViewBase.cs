namespace VGame.YIUI.Phone
{
	public abstract class LinkViewBase : BaseView
	{
		public const string PkgName = "Phone";

		public const string ResName = "LinkView";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/LinkView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComLinkViewUIAnimationAdapter { get; private set; }

		public RawImage u_ComLinkContentRawImage { get; private set; }

		public ProceduralImage u_ComLinkProgressImage { get; private set; }

		protected sealed override void UIBind()
		{
			((LinkViewBase)(this)).u_ComLinkViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLinkViewUIAnimationAdapter")));
			((LinkViewBase)(this)).u_ComLinkContentRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComLinkContentRawImage")));
			((LinkViewBase)(this)).u_ComLinkProgressImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComLinkProgressImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
