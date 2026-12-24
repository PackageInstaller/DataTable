namespace VGame.YIUI.BattleAgainstOpening
{
	public abstract class Item_BrustPoint_TipsBase : BaseComponent
	{
		public const string PkgName = "BattleAgainstOpening";

		public const string ResName = "Item_BrustPoint_Tips";

		public const string ResLoadPath = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_BrustPoint_Tips.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public Animator u_ComItem_BrustPoint_TipsAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BrustPoint_TipsBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_BrustPoint_TipsBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_BrustPoint_TipsBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_BrustPoint_TipsBase)(this)).u_ComItem_BrustPoint_TipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_BrustPoint_TipsAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
