namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class BattleDetailNameGroupBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "BattleDetailNameGroup";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/BattleDetailsPopup/BattleDetailNameGroup.prefab";

		public TextMeshProUGUI u_ComTxt_Name_3TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_1TextMeshProUGUI { get; private set; }

		public RectTransform u_ComBg_ComphValueRectTransform { get; private set; }

		public UIDataValueInt u_DataLv { get; private set; }

		public UIDataValueInt u_DataScore { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDetailNameGroupBase)(this)).u_ComTxt_Name_3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_3TextMeshProUGUI")));
			((BattleDetailNameGroupBase)(this)).u_ComTxt_Name_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_1TextMeshProUGUI")));
			((BattleDetailNameGroupBase)(this)).u_ComBg_ComphValueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_ComphValueRectTransform")));
			((BattleDetailNameGroupBase)(this)).u_DataLv = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataLv")));
			((BattleDetailNameGroupBase)(this)).u_DataScore = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataScore")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
