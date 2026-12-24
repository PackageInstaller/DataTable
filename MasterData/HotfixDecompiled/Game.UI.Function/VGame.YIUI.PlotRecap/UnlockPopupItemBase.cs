namespace VGame.YIUI.PlotRecap
{
	public abstract class UnlockPopupItemBase : BaseComponent
	{
		public const string PkgName = "PlotRecap";

		public const string ResName = "UnlockPopupItem";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/DependentRes/UnlockPopupItem.prefab";

		public TextMeshProUGUI u_ComLockedText { get; private set; }

		protected sealed override void UIBind()
		{
			((UnlockPopupItemBase)(this)).u_ComLockedText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLockedText")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
