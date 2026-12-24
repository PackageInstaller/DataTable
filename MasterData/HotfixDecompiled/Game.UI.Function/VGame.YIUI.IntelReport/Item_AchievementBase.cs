namespace VGame.YIUI.IntelReport
{
	public abstract class Item_AchievementBase : BaseComponent
	{
		public const string PkgName = "IntelReport";

		public const string ResName = "Item_Achievement";

		public const string ResLoadPath = "VGameUI/IntelReport/Prefabs/DependentRes/Item_Achievement.prefab";

		public RectTransform u_ComLockRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NmeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConditionTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DateTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_LockImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AchievementBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((Item_AchievementBase)(this)).u_ComTxt_NmeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NmeTextMeshProUGUI")));
			((Item_AchievementBase)(this)).u_ComTxt_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConditionTextMeshProUGUI")));
			((Item_AchievementBase)(this)).u_ComTxt_DateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DateTextMeshProUGUI")));
			((Item_AchievementBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_AchievementBase)(this)).u_ComImg_LockImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LockImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
