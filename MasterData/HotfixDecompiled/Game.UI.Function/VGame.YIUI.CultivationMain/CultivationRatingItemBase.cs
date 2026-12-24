namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationRatingItemBase : BaseComponent
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationRatingItem";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/CultivationRatingItem.prefab";

		public TextMeshProUGUI u_ComText_RatingGradeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_RatingScoreTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_TeamNameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationRatingItemBase)(this)).u_ComText_RatingGradeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_RatingGradeTextMeshProUGUI")));
			((CultivationRatingItemBase)(this)).u_ComText_RatingScoreTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_RatingScoreTextMeshProUGUI")));
			((CultivationRatingItemBase)(this)).u_ComText_TeamNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TeamNameTextMeshProUGUI")));
			((CultivationRatingItemBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
