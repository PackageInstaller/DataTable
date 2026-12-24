namespace VGame.YIUI.SkillDisplayHud
{
	public abstract class Item_SkillTipsBase : BaseComponent
	{
		public const string PkgName = "SkillDisplayHud";

		public const string ResName = "Item_SkillTips";

		public const string ResLoadPath = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_SkillTips.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public RectTransform u_ComHeadRectTransform { get; private set; }

		public Image u_ComBg_SkillImage { get; private set; }

		public Image u_ComImg_SkillImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_SkillDescTextMeshProUGUI { get; private set; }

		public Animator u_ComItem_SkillTipsAnimator { get; private set; }

		public RectTransform u_ComInfoRectTransform { get; private set; }

		public UIStateBinder u_ComIsActive { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillTipsBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SkillTipsBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_SkillTipsBase)(this)).u_ComHeadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadRectTransform")));
			((Item_SkillTipsBase)(this)).u_ComBg_SkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_SkillImage")));
			((Item_SkillTipsBase)(this)).u_ComImg_SkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SkillImage")));
			((Item_SkillTipsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SkillDescTextMeshProUGUI")));
			((Item_SkillTipsBase)(this)).u_ComItem_SkillTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_SkillTipsAnimator")));
			((Item_SkillTipsBase)(this)).u_ComInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComInfoRectTransform")));
			((Item_SkillTipsBase)(this)).u_ComIsActive = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsActive")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
