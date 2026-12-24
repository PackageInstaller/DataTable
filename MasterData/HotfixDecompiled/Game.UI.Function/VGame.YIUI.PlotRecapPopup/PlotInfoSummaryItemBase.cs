namespace VGame.YIUI.PlotRecapPopup
{
	public abstract class PlotInfoSummaryItemBase : BaseComponent
	{
		public const string PkgName = "PlotRecapPopup";

		public const string ResName = "PlotInfoSummaryItem";

		public const string ResLoadPath = "VGameUI/PlotRecapPopup/Prefabs/DependentRes/PlotInfoSummaryItem.prefab";

		public TextMeshProUGUI u_ComText { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((PlotInfoSummaryItemBase)(this)).u_ComText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText")));
			((PlotInfoSummaryItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
