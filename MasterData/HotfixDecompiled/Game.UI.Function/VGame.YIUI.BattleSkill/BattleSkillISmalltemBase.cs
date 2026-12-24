namespace VGame.YIUI.BattleSkill
{
	public abstract class BattleSkillISmalltemBase : BaseComponent
	{
		public const string PkgName = "BattleSkill";

		public const string ResName = "BattleSkillISmalltem";

		public const string ResLoadPath = "VGameUI/BattleSkill/Prefabs/Item/BattleSkillISmalltem.prefab";

		public Image u_ComSkillIconImage { get; private set; }

		public TextMeshProUGUI u_ComSkillNameTextMeshProUGUI { get; private set; }

		public Image u_ComImageBgImage { get; private set; }

		public Image u_ComImageLightImage { get; private set; }

		public Image u_ComCharacterIconImage { get; private set; }

		public Image u_ComSkillIconBgImage { get; private set; }

		public Animator u_ComBattleSkillISmalltemAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleSkillISmalltemBase)(this)).u_ComSkillIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComSkillIconImage")));
			((BattleSkillISmalltemBase)(this)).u_ComSkillNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSkillNameTextMeshProUGUI")));
			((BattleSkillISmalltemBase)(this)).u_ComImageBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageBgImage")));
			((BattleSkillISmalltemBase)(this)).u_ComImageLightImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageLightImage")));
			((BattleSkillISmalltemBase)(this)).u_ComCharacterIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCharacterIconImage")));
			((BattleSkillISmalltemBase)(this)).u_ComSkillIconBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComSkillIconBgImage")));
			((BattleSkillISmalltemBase)(this)).u_ComBattleSkillISmalltemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleSkillISmalltemAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
