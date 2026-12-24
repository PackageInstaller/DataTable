namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_Buff_SkillBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_Buff_Skill";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Buff_Skill.prefab";

		public UIAnimationAdapter u_ComItem_Buff_SkillUIAnimationAdapter { get; private set; }

		public RectTransform u_ComNonEmptyRectTransform { get; private set; }

		public UIButton u_ComUIButton { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Buff_SkillBase)(this)).u_ComItem_Buff_SkillUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Buff_SkillUIAnimationAdapter")));
			((Item_Buff_SkillBase)(this)).u_ComNonEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNonEmptyRectTransform")));
			((Item_Buff_SkillBase)(this)).u_ComUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComUIButton")));
			((Item_Buff_SkillBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Buff_SkillBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Buff_SkillBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
