namespace VGame.YIUI.PlotRecapPopup
{
	public abstract class PlotInfoPopUpViewBase : BaseView
	{
		public enum ETwomodes
		{
			MixImgTxt,
			Text
		}

		public const string PkgName = "PlotRecapPopup";

		public const string ResName = "PlotInfoPopUpView";

		public const string ResLoadPath = "VGameUI/PlotRecapPopup/Prefabs/PlotInfoPopUpView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComBranchImage { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComBranchText { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComTextOnly { get; private set; }

		public UIStateBinder u_ComTwomodes { get; private set; }

		protected sealed override void UIBind()
		{
			((PlotInfoPopUpViewBase)(this)).u_ComBranchImage = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComBranchImage")));
			((PlotInfoPopUpViewBase)(this)).u_ComBranchText = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComBranchText")));
			((PlotInfoPopUpViewBase)(this)).u_ComTextOnly = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComTextOnly")));
			((PlotInfoPopUpViewBase)(this)).u_ComTwomodes = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTwomodes")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTwomodes(ETwomodes stateEnum)
		{
			((UIStateBinder)(((PlotInfoPopUpViewBase)(this)).u_ComTwomodes)).ApplyState(((int)stateEnum));
		}
	}
}
