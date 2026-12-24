namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class Item_SkillRatingBase : BaseComponent
	{
		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "Item_SkillRating";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_SkillRating.prefab";

		public UIAnimationAdapter u_ComItem_SkillRatingUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Item_Common_Rating_Small u_UIItem_Common_Rating_Small { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillRatingBase)(this)).u_ComItem_SkillRatingUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_SkillRatingUIAnimationAdapter")));
			((Item_SkillRatingBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SkillRatingBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SkillRatingBase)(this)).u_UIItem_Common_Rating_Small = (Item_Common_Rating_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Common_Rating_Small>((string)("Item_Common_Rating_Small")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
