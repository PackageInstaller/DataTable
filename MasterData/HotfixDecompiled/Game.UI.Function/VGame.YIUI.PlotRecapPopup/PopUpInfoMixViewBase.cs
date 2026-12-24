namespace VGame.YIUI.PlotRecapPopup
{
	public abstract class PopUpInfoMixViewBase : BaseView
	{
		public enum Estate
		{
			picture,
			noPicture
		}

		public const string PkgName = "PlotRecapPopup";

		public const string ResName = "PopUpInfoMixView";

		public const string ResLoadPath = "VGameUI/PlotRecapPopup/Prefabs/PopUpInfoMixView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComState { get; private set; }

		public Image u_ComImg_PictureImage { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect_1 { get; private set; }

		public RectTransform u_ComImg_GradientRectTransform { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((PopUpInfoMixViewBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((PopUpInfoMixViewBase)(this)).u_ComImg_PictureImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PictureImage")));
			((PopUpInfoMixViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect_1 = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect_1")));
			((PopUpInfoMixViewBase)(this)).u_ComImg_GradientRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_GradientRectTransform")));
			((PopUpInfoMixViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatestate(Estate stateEnum)
		{
			((UIStateBinder)(((PopUpInfoMixViewBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
