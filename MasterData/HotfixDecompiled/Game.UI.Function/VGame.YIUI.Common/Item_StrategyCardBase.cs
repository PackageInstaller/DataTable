namespace VGame.YIUI.Common
{
	public abstract class Item_StrategyCardBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_StrategyCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StrategyCard.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Image u_ComImg_NumImage { get; private set; }

		public Image u_ComPic_LogoImage { get; private set; }

		public RectTransform u_ComBg_CoverRectTransform { get; private set; }

		public Image u_ComImg_Num_EmptyImage { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public RectTransform u_ComNormalRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StrategyCardBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_StrategyCardBase)(this)).u_ComImg_NumImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_NumImage")));
			((Item_StrategyCardBase)(this)).u_ComPic_LogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_LogoImage")));
			((Item_StrategyCardBase)(this)).u_ComBg_CoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_CoverRectTransform")));
			((Item_StrategyCardBase)(this)).u_ComImg_Num_EmptyImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Num_EmptyImage")));
			((Item_StrategyCardBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((Item_StrategyCardBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
