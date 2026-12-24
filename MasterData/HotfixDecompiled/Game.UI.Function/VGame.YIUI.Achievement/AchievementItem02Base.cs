namespace VGame.YIUI.Achievement
{
	public abstract class AchievementItem02Base : BaseComponent
	{
		public const string PkgName = "Achievement";

		public const string ResName = "AchievementItem02";

		public const string ResLoadPath = "VGameUI/Achievement/Prefabs/DependentRes/Item/AchievementItem02.prefab";

		public Animator u_ComAchievementItem02Animator { get; private set; }

		public UIStateBinder u_ComColorswtiching { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIDataValueInt u_DataCurrentValue { get; private set; }

		public UIDataValueInt u_DataNeedValue { get; private set; }

		protected sealed override void UIBind()
		{
			((AchievementItem02Base)(this)).u_ComAchievementItem02Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComAchievementItem02Animator")));
			((AchievementItem02Base)(this)).u_ComColorswtiching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColorswtiching")));
			((AchievementItem02Base)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((AchievementItem02Base)(this)).u_DataCurrentValue = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataCurrentValue")));
			((AchievementItem02Base)(this)).u_DataNeedValue = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataNeedValue")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
