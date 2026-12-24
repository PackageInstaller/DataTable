namespace VGame.YIUI.IntelReport
{
	public abstract class Item_ScheduleBase : BaseComponent
	{
		public const string PkgName = "IntelReport";

		public const string ResName = "Item_Schedule";

		public const string ResLoadPath = "VGameUI/IntelReport/Prefabs/DependentRes/Item_Schedule.prefab";

		public RectTransform u_ComNormalRectTransform { get; private set; }

		public RectTransform u_ComSuccessRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_DateTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTxt_VSRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScheduleBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
			((Item_ScheduleBase)(this)).u_ComSuccessRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSuccessRectTransform")));
			((Item_ScheduleBase)(this)).u_ComTxt_DateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DateTextMeshProUGUI")));
			((Item_ScheduleBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_ScheduleBase)(this)).u_ComTxt_VSRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_VSRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
