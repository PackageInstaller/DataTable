namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class CharacterSpecialityBase : BaseComponent
	{
		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "CharacterSpeciality";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/CharacterSpeciality.prefab";

		public TextMeshProUGUI u_ComText_LevelTextMeshProUGUI { get; private set; }

		public Animator u_ComRoleItemAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((CharacterSpecialityBase)(this)).u_ComText_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LevelTextMeshProUGUI")));
			((CharacterSpecialityBase)(this)).u_ComRoleItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComRoleItemAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
