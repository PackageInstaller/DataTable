namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamRating_1Base : BaseComponent
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamRating_1";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamRating_1.prefab";

		public ProceduralImage u_ComBg_Rank_1ProceduralImage { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ScoreTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamRating_1Base)(this)).u_ComBg_Rank_1ProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComBg_Rank_1ProceduralImage")));
			((Item_TeamRating_1Base)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_TeamRating_1Base)(this)).u_ComTxt_RankTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankTextMeshProUGUI")));
			((Item_TeamRating_1Base)(this)).u_ComTxt_ScoreTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ScoreTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
