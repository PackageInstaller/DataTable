namespace VGame.YIUI.SkillDisplayHud
{
	public abstract class Item_SkillBase : BaseComponent
	{
		public const string PkgName = "SkillDisplayHud";

		public const string ResName = "Item_Skill";

		public const string ResLoadPath = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_Skill.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComHeadRectTransform { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public Image u_ComBg_SkillImage { get; private set; }

		public Animator u_ComItem_SkillAnimator { get; private set; }

		public Image u_ComImg_Icon_greyImage { get; private set; }

		public Image u_ComImg_effectImage { get; private set; }

		public RectTransform u_ComUI_Item_Skill_EffectRectTransform { get; private set; }

		public UIStateBinder u_ComIsRight { get; private set; }

		public Item_SkillTips u_UIItem_SkillTips { get; private set; }

		public Item_SkillTips u_UIItem_SkillTipsRight { get; private set; }

		public List<Item_SkillTips> Item_SkillTipsList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SkillBase)(this)).u_ComHeadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadRectTransform")));
			((Item_SkillBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_SkillBase)(this)).u_ComBg_SkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_SkillImage")));
			((Item_SkillBase)(this)).u_ComItem_SkillAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_SkillAnimator")));
			((Item_SkillBase)(this)).u_ComImg_Icon_greyImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Icon_greyImage")));
			((Item_SkillBase)(this)).u_ComImg_effectImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_effectImage")));
			((Item_SkillBase)(this)).u_ComUI_Item_Skill_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_Item_Skill_EffectRectTransform")));
			((Item_SkillBase)(this)).u_ComIsRight = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsRight")));
			((Item_SkillBase)(this)).u_UIItem_SkillTips = (Item_SkillTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillTips>((string)("Item_SkillTips")));
			((Item_SkillBase)(this)).u_UIItem_SkillTipsRight = (Item_SkillTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillTips>((string)("Item_SkillTipsRight")));
			((Item_SkillBase)(this)).Item_SkillTipsList = (List<Item_SkillTips>)(new List<Item_SkillTips>(2)
			{
				((Item_SkillBase)(this)).u_UIItem_SkillTips,
				((Item_SkillBase)(this)).u_UIItem_SkillTipsRight
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
