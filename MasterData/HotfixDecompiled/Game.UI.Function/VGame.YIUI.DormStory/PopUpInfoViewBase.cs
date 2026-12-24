namespace VGame.YIUI.DormStory
{
	public abstract class PopUpInfoViewBase : BaseView
	{
		public enum Estate
		{
			State0_picture,
			State1_noPicture
		}

		public const string PkgName = "DormStory";

		public const string ResName = "PopUpInfoView";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/PopUpInfoView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIStateBinder u_ComState { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public Image u_ComImg_PictureImage { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect_1 { get; private set; }

		public RectTransform u_ComImg_GradientRectTransform { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public RectTransform u_ComContentRectTransform_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((PopUpInfoViewBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((PopUpInfoViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((PopUpInfoViewBase)(this)).u_ComImg_PictureImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PictureImage")));
			((PopUpInfoViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect_1 = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect_1")));
			((PopUpInfoViewBase)(this)).u_ComImg_GradientRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_GradientRectTransform")));
			((PopUpInfoViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((PopUpInfoViewBase)(this)).u_ComContentRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform_1")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatestate(Estate stateEnum)
		{
			((UIStateBinder)(((PopUpInfoViewBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
