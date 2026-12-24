namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamRating_3Base : BaseComponent
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamRating_3";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamRating_3.prefab";

		public Image u_ComBg_Rank_1Image { get; private set; }

		public Image u_ComBg_Rank_2Image { get; private set; }

		public Image u_ComBg_Rank_3Image { get; private set; }

		public Image u_ComBg_Rank_4Image { get; private set; }

		public Image u_ComBg_Rank_5Image { get; private set; }

		public Image u_ComImageImage { get; private set; }

		public Image u_ComImage_1Image { get; private set; }

		public Image u_ComImage_2Image { get; private set; }

		public Image u_ComImage_3Image { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ScoreTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamRating_3Base)(this)).u_ComBg_Rank_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Rank_1Image")));
			((Item_TeamRating_3Base)(this)).u_ComBg_Rank_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Rank_2Image")));
			((Item_TeamRating_3Base)(this)).u_ComBg_Rank_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Rank_3Image")));
			((Item_TeamRating_3Base)(this)).u_ComBg_Rank_4Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Rank_4Image")));
			((Item_TeamRating_3Base)(this)).u_ComBg_Rank_5Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Rank_5Image")));
			((Item_TeamRating_3Base)(this)).u_ComImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageImage")));
			((Item_TeamRating_3Base)(this)).u_ComImage_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImage_1Image")));
			((Item_TeamRating_3Base)(this)).u_ComImage_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImage_2Image")));
			((Item_TeamRating_3Base)(this)).u_ComImage_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImage_3Image")));
			((Item_TeamRating_3Base)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_TeamRating_3Base)(this)).u_ComTxt_RankTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankTextMeshProUGUI")));
			((Item_TeamRating_3Base)(this)).u_ComTxt_ScoreTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ScoreTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
