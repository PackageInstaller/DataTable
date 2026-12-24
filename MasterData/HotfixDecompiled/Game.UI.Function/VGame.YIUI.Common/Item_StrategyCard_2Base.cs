namespace VGame.YIUI.Common
{
	public abstract class Item_StrategyCard_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_StrategyCard_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StrategyCard_2.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComBondTag3Image { get; private set; }

		public Image u_ComBondTag1Image { get; private set; }

		public Image u_ComBondTag2Image { get; private set; }

		public RectTransform u_ComBg_CoverRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StrategyCard_2Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_StrategyCard_2Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_StrategyCard_2Base)(this)).u_ComBondTag3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBondTag3Image")));
			((Item_StrategyCard_2Base)(this)).u_ComBondTag1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBondTag1Image")));
			((Item_StrategyCard_2Base)(this)).u_ComBondTag2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBondTag2Image")));
			((Item_StrategyCard_2Base)(this)).u_ComBg_CoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_CoverRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
