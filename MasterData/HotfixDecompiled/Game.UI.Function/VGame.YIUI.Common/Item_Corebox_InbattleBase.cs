namespace VGame.YIUI.Common
{
	public abstract class Item_Corebox_InbattleBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Corebox_Inbattle";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_Corebox_Inbattle.prefab";

		public UIAnimationAdapter u_ComItem_Corebox_InbattleUIAnimationAdapter { get; private set; }

		public Image u_ComBg_CoreBoxImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_CoreRankImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Corebox_InbattleBase)(this)).u_ComItem_Corebox_InbattleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Corebox_InbattleUIAnimationAdapter")));
			((Item_Corebox_InbattleBase)(this)).u_ComBg_CoreBoxImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_CoreBoxImage")));
			((Item_Corebox_InbattleBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Corebox_InbattleBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_Corebox_InbattleBase)(this)).u_ComImg_CoreRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CoreRankImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
