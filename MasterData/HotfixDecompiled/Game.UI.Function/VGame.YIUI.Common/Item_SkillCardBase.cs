namespace VGame.YIUI.Common
{
	public abstract class Item_SkillCardBase : BaseComponent
	{
		public enum EState
		{
			Normal,
			Empty
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_SkillCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_SkillCard.prefab";

		public Image u_ComBg_AddImage { get; private set; }

		public Image u_ComBg_CardImage { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_SelectFrameImage { get; private set; }

		public Image u_ComLockedImage { get; private set; }

		public RectTransform u_ComImg_SelectFrameRectTransform { get; private set; }

		public Animator u_ComItem_SkillCardAnimator { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public RectTransform u_ComPlus_IconRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillCardBase)(this)).u_ComBg_AddImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_AddImage")));
			((Item_SkillCardBase)(this)).u_ComBg_CardImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_CardImage")));
			((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
			((Item_SkillCardBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SkillCardBase)(this)).u_ComImg_SelectFrameImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SelectFrameImage")));
			((Item_SkillCardBase)(this)).u_ComLockedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLockedImage")));
			((Item_SkillCardBase)(this)).u_ComImg_SelectFrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrameRectTransform")));
			((Item_SkillCardBase)(this)).u_ComItem_SkillCardAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_SkillCardAnimator")));
			((Item_SkillCardBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_SkillCardBase)(this)).u_ComPlus_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlus_IconRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_SkillCardBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
