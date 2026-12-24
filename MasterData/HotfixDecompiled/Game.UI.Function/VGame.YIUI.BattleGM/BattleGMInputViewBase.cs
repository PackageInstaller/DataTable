namespace VGame.YIUI.BattleGM
{
	public abstract class BattleGMInputViewBase : BaseView
	{
		public const string PkgName = "BattleGM";

		public const string ResName = "BattleGMInputView";

		public const string ResLoadPath = "VGameUI/BattleGM/Prefabs/BattleGMInputView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public TMP_Dropdown u_ComCategoryDropdownTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComVKeyDropdownTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComChangeRoleDropdownTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComChangeSkillDropdownTMP_Dropdown { get; private set; }

		public Toggle u_ComEnemyToggleToggle { get; private set; }

		public UIButton u_ComInputButtonUIButton { get; private set; }

		public UIButton u_ComButtonCloseUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleGMInputViewBase)(this)).u_ComCategoryDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComCategoryDropdownTMP_Dropdown")));
			((BattleGMInputViewBase)(this)).u_ComVKeyDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComVKeyDropdownTMP_Dropdown")));
			((BattleGMInputViewBase)(this)).u_ComChangeRoleDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComChangeRoleDropdownTMP_Dropdown")));
			((BattleGMInputViewBase)(this)).u_ComChangeSkillDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComChangeSkillDropdownTMP_Dropdown")));
			((BattleGMInputViewBase)(this)).u_ComEnemyToggleToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComEnemyToggleToggle")));
			((BattleGMInputViewBase)(this)).u_ComInputButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComInputButtonUIButton")));
			((BattleGMInputViewBase)(this)).u_ComButtonCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonCloseUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
