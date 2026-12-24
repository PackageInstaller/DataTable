namespace VGame.YIUI.SkillDisplayHud
{
	public abstract class Item_SkillClickTipsBase : BaseComponent
	{
		public const string PkgName = "SkillDisplayHud";

		public const string ResName = "Item_SkillClickTips";

		public const string ResLoadPath = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_SkillClickTips.prefab";

		public TextMeshProUGUI u_ComTxt_SkillDescTextMeshProUGUI { get; private set; }

		public Image u_ComImg_SkillImage { get; private set; }

		public Animator u_ComItem_SkillClickTipsAnimator { get; private set; }

		public UIStateBinder u_ComIsActive { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillClickTipsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SkillDescTextMeshProUGUI")));
			((Item_SkillClickTipsBase)(this)).u_ComImg_SkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SkillImage")));
			((Item_SkillClickTipsBase)(this)).u_ComItem_SkillClickTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_SkillClickTipsAnimator")));
			((Item_SkillClickTipsBase)(this)).u_ComIsActive = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsActive")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
