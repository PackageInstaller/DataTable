namespace VGame.YIUI.TeamAdjustment
{
	public abstract class Item_CoreRankBase : BaseComponent
	{
		public enum ECoreColors
		{
			Yellow,
			Purple,
			Blue,
			Green,
			Grey
		}

		public const string PkgName = "TeamAdjustment";

		public const string ResName = "Item_CoreRank";

		public const string ResLoadPath = "VGameUI/TeamAdjustment/Prefabs/Item/Item_CoreRank.prefab";

		public UIStateBinder u_ComCoreColors { get; private set; }

		public Image u_ComBg_RankImage { get; private set; }

		public Image u_ComImg_Deco_1Image { get; private set; }

		public Image u_ComImg_Deco_2Image { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CoreRankBase)(this)).u_ComCoreColors = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCoreColors")));
			((Item_CoreRankBase)(this)).u_ComBg_RankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_RankImage")));
			((Item_CoreRankBase)(this)).u_ComImg_Deco_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Deco_1Image")));
			((Item_CoreRankBase)(this)).u_ComImg_Deco_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Deco_2Image")));
			((Item_CoreRankBase)(this)).u_ComTxt_DecoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI")));
			((Item_CoreRankBase)(this)).u_ComTxt_RankTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCoreColors(ECoreColors stateEnum)
		{
			((UIStateBinder)(((Item_CoreRankBase)(this)).u_ComCoreColors)).ApplyState(((int)stateEnum));
		}
	}
}
