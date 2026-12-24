namespace VGame.YIUI.Common
{
	public abstract class StyleViewComponentBase : BaseComponent
	{
		public enum EType
		{
			Magnify,
			NormalSize,
			BoardEditor
		}

		public const string PkgName = "Common";

		public const string ResName = "StyleViewComponent";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/StyleViewComponent.prefab";

		public UIStateBinder u_ComType { get; private set; }

		public UIAnimationAdapter u_ComStyleViewComponentUIAnimationAdapter { get; private set; }

		public UIButton u_ComCloseButton { get; private set; }

		public RectTransform u_ComCharacterInfoRectTransform { get; private set; }

		public ProceduralImage u_ComImg_BgProceduralImage { get; private set; }

		public RectTransform u_ComImg_DecoRectTransform { get; private set; }

		public Group_StyleSkillCard u_UIGroup_StyleSkillCard { get; private set; }

		public Group_StyleSkillList u_UIGroup_StyleSkillList { get; private set; }

		public Pnl_StyleDetail u_UIPnl_StyleDetail { get; private set; }

		public Pnl_StyleList u_UIPnl_StyleList { get; private set; }

		protected sealed override void UIBind()
		{
			((StyleViewComponentBase)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
			((StyleViewComponentBase)(this)).u_ComStyleViewComponentUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComStyleViewComponentUIAnimationAdapter")));
			((StyleViewComponentBase)(this)).u_ComCloseButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseButton")));
			((StyleViewComponentBase)(this)).u_ComCharacterInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCharacterInfoRectTransform")));
			((StyleViewComponentBase)(this)).u_ComImg_BgProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_BgProceduralImage")));
			((StyleViewComponentBase)(this)).u_ComImg_DecoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DecoRectTransform")));
			((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillCard = (Group_StyleSkillCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_StyleSkillCard>((string)("Group_StyleSkillCard")));
			((StyleViewComponentBase)(this)).u_UIGroup_StyleSkillList = (Group_StyleSkillList)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_StyleSkillList>((string)("Group_StyleSkillList")));
			((StyleViewComponentBase)(this)).u_UIPnl_StyleDetail = (Pnl_StyleDetail)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_StyleDetail>((string)("Pnl_StyleDetail")));
			((StyleViewComponentBase)(this)).u_UIPnl_StyleList = (Pnl_StyleList)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_StyleList>((string)("Pnl_StyleList")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateType(EType stateEnum)
		{
			((UIStateBinder)(((StyleViewComponentBase)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}
	}
}
