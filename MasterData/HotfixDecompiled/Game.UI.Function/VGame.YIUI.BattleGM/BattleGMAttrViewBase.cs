namespace VGame.YIUI.BattleGM
{
	public abstract class BattleGMAttrViewBase : BaseView
	{
		public const string PkgName = "BattleGM";

		public const string ResName = "BattleGMAttrView";

		public const string ResLoadPath = "VGameUI/BattleGM/Prefabs/BattleGMAttrView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)(0);

		public override EUICategory Category => (EUICategory)(0);

		public TMP_Dropdown u_ComTeamDropdownTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComPlayerDropdownTMP_Dropdown { get; private set; }

		public RectTransform u_ComTeamAttrContainerRectTransform { get; private set; }

		public RectTransform u_ComUnitAttrContainerRectTransform { get; private set; }

		public UIButton u_ComButtonCloseUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleGMAttrViewBase)(this)).u_ComTeamDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComTeamDropdownTMP_Dropdown")));
			((BattleGMAttrViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComPlayerDropdownTMP_Dropdown")));
			((BattleGMAttrViewBase)(this)).u_ComTeamAttrContainerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeamAttrContainerRectTransform")));
			((BattleGMAttrViewBase)(this)).u_ComUnitAttrContainerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnitAttrContainerRectTransform")));
			((BattleGMAttrViewBase)(this)).u_ComButtonCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonCloseUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
