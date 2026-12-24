namespace VGame.YIUI.BattleSkill
{
	public abstract class BattleSkillItemBase : BaseComponent
	{
		public const string PkgName = "BattleSkill";

		public const string ResName = "BattleSkillItem";

		public const string ResLoadPath = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/BattleSkillItem.prefab";

		public Image u_ComPic_Head_BigImage { get; private set; }

		public Image u_ComPic_Icon_BigImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_BigTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Desc_BigTextMeshProUGUI { get; private set; }

		public Image u_ComPic_HeadImage { get; private set; }

		public Image u_ComPic_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGroupRectTransform { get; private set; }

		public Animator u_ComGroupAnimator { get; private set; }

		public TextAnimation u_ComTxt_Desc_BigTextAnimation { get; private set; }

		public UIDataValueString u_DataSkillName { get; private set; }

		public UIDataValueString u_DataSkillDesc { get; private set; }

		public UIDataValueBool u_DataIsFirst { get; private set; }

		public UIDataValueBool u_DataIsTeammate { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleSkillItemBase)(this)).u_ComPic_Head_BigImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_Head_BigImage")));
			((BattleSkillItemBase)(this)).u_ComPic_Icon_BigImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_Icon_BigImage")));
			((BattleSkillItemBase)(this)).u_ComTxt_Name_BigTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_BigTextMeshProUGUI")));
			((BattleSkillItemBase)(this)).u_ComTxt_Desc_BigTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Desc_BigTextMeshProUGUI")));
			((BattleSkillItemBase)(this)).u_ComPic_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_HeadImage")));
			((BattleSkillItemBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
			((BattleSkillItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((BattleSkillItemBase)(this)).u_ComGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGroupRectTransform")));
			((BattleSkillItemBase)(this)).u_ComGroupAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComGroupAnimator")));
			((BattleSkillItemBase)(this)).u_ComTxt_Desc_BigTextAnimation = (TextAnimation)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextAnimation>((string)("u_ComTxt_Desc_BigTextAnimation")));
			((BattleSkillItemBase)(this)).u_DataSkillName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataSkillName")));
			((BattleSkillItemBase)(this)).u_DataSkillDesc = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataSkillDesc")));
			((BattleSkillItemBase)(this)).u_DataIsFirst = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataIsFirst")));
			((BattleSkillItemBase)(this)).u_DataIsTeammate = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataIsTeammate")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
