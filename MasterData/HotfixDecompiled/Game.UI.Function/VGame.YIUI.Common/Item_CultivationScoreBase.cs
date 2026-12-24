namespace VGame.YIUI.Common
{
	public abstract class Item_CultivationScoreBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CultivationScore";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CultivationScore.prefab";

		public TextMeshProUGUI u_ComTxt_ScoreTextMeshProUGUI { get; private set; }

		public ProceduralImage u_ComBg_RankProceduralImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Rank_STextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CultivationScoreBase)(this)).u_ComTxt_ScoreTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ScoreTextMeshProUGUI")));
			((Item_CultivationScoreBase)(this)).u_ComBg_RankProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComBg_RankProceduralImage")));
			((Item_CultivationScoreBase)(this)).u_ComTxt_RankTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankTextMeshProUGUI")));
			((Item_CultivationScoreBase)(this)).u_ComTxt_Rank_STextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Rank_STextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
