namespace VGame.YIUI.SideHud
{
	public abstract class Item_SkillBar_SkillBase : BaseComponent
	{
		public enum Etype
		{
			blue,
			red
		}

		public enum ESkillType
		{
			Noraml,
			Ultimate
		}

		public enum ESkillStates
		{
			Normal,
			Gray,
			Disabled,
			Seal
		}

		public const string PkgName = "SideHud";

		public const string ResName = "Item_SkillBar_Skill";

		public const string ResLoadPath = "VGameUI/SideHud/Prefabs/Item_SkillBar_Skill.prefab";

		public UIStateBinder u_ComTypeUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComSkillType { get; private set; }

		public UIStateBinder u_ComSkillStates { get; private set; }

		public Image u_ComImg_Active_CDImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComPlus_IconRectTransform { get; private set; }

		public RectTransform u_ComNumRectTransform { get; private set; }

		public TextMeshProUGUI u_ComRef_Txt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPrgRectTransform { get; private set; }

		public Image u_ComImg_PrgImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_PrgTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickYIUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillBar_SkillBase)(this)).u_ComTypeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeUIStateBinder")));
			((Item_SkillBar_SkillBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_SkillBar_SkillBase)(this)).u_ComSkillType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSkillType")));
			((Item_SkillBar_SkillBase)(this)).u_ComSkillStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSkillStates")));
			((Item_SkillBar_SkillBase)(this)).u_ComImg_Active_CDImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Active_CDImage")));
			((Item_SkillBar_SkillBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SkillBar_SkillBase)(this)).u_ComPlus_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlus_IconRectTransform")));
			((Item_SkillBar_SkillBase)(this)).u_ComNumRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNumRectTransform")));
			((Item_SkillBar_SkillBase)(this)).u_ComRef_Txt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRef_Txt_NumTextMeshProUGUI")));
			((Item_SkillBar_SkillBase)(this)).u_ComPrgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPrgRectTransform")));
			((Item_SkillBar_SkillBase)(this)).u_ComImg_PrgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PrgImage")));
			((Item_SkillBar_SkillBase)(this)).u_ComTxt_PrgTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PrgTextMeshProUGUI")));
			((Item_SkillBar_SkillBase)(this)).u_ComClickYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickYIUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Item_SkillBar_SkillBase)(this)).u_ComTypeUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSkillType(ESkillType stateEnum)
		{
			((UIStateBinder)(((Item_SkillBar_SkillBase)(this)).u_ComSkillType)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSkillStates(ESkillStates stateEnum)
		{
			((UIStateBinder)(((Item_SkillBar_SkillBase)(this)).u_ComSkillStates)).ApplyState(((int)stateEnum));
		}
	}
}
