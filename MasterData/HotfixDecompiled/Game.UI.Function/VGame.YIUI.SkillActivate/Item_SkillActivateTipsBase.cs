namespace VGame.YIUI.SkillActivate
{
	public abstract class Item_SkillActivateTipsBase : BaseComponent
	{
		public enum EIsActive
		{
			State0_DeActive,
			State1_Active
		}

		public const string PkgName = "SkillActivate";

		public const string ResName = "Item_SkillActivateTips";

		public const string ResLoadPath = "VGameUI/SkillActivate/Prefabs/DependentRes/Item_SkillActivateTips.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public RectTransform u_ComHeadRectTransform { get; private set; }

		public Image u_ComImg_SkillImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_SkillDescTextMeshProUGUI { get; private set; }

		public Animator u_ComItem_SkillTipsAnimator { get; private set; }

		public RectTransform u_ComInfoRectTransform { get; private set; }

		public UIStateBinder u_ComIsActive { get; private set; }

		public Image u_ComBg_SkillImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillActivateTipsBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SkillActivateTipsBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_SkillActivateTipsBase)(this)).u_ComHeadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadRectTransform")));
			((Item_SkillActivateTipsBase)(this)).u_ComImg_SkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SkillImage")));
			((Item_SkillActivateTipsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SkillDescTextMeshProUGUI")));
			((Item_SkillActivateTipsBase)(this)).u_ComItem_SkillTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_SkillTipsAnimator")));
			((Item_SkillActivateTipsBase)(this)).u_ComInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComInfoRectTransform")));
			((Item_SkillActivateTipsBase)(this)).u_ComIsActive = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsActive")));
			((Item_SkillActivateTipsBase)(this)).u_ComBg_SkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_SkillImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStateIsActive(EIsActive stateEnum)
		{
			((UIStateBinder)(((Item_SkillActivateTipsBase)(this)).u_ComIsActive)).ApplyState(((int)stateEnum));
		}
	}
}
