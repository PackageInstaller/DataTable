namespace VGame.YIUI.IntelReport
{
	public abstract class IntelReport_DailyInfoBase : BaseComponent
	{
		public const string PkgName = "IntelReport";

		public const string ResName = "IntelReport_DailyInfo";

		public const string ResLoadPath = "VGameUI/IntelReport/Prefabs/DependentRes/IntelReport_DailyInfo.prefab";

		public TextMeshProUGUI u_ComDailyInfoTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((IntelReport_DailyInfoBase)(this)).u_ComDailyInfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDailyInfoTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
