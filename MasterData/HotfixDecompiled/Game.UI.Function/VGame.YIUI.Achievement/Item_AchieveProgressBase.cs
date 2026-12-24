namespace VGame.YIUI.Achievement
{
	public abstract class Item_AchieveProgressBase : BaseComponent
	{
		public enum EValueColor
		{
			Normal,
			Gray
		}

		public const string PkgName = "Achievement";

		public const string ResName = "Item_AchieveProgress";

		public const string ResLoadPath = "VGameUI/Achievement/Prefabs/DependentRes/Item/Item_AchieveProgress.prefab";

		public UIAnimationAdapter u_ComItem_AchieveProgressUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComValueColor { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIDataValueInt u_DataCurrentValue { get; private set; }

		public UIDataValueInt u_DataNeedValue { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AchieveProgressBase)(this)).u_ComItem_AchieveProgressUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AchieveProgressUIAnimationAdapter")));
			((Item_AchieveProgressBase)(this)).u_ComValueColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComValueColor")));
			((Item_AchieveProgressBase)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((Item_AchieveProgressBase)(this)).u_DataCurrentValue = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataCurrentValue")));
			((Item_AchieveProgressBase)(this)).u_DataNeedValue = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataNeedValue")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateValueColor(EValueColor stateEnum)
		{
			((UIStateBinder)(((Item_AchieveProgressBase)(this)).u_ComValueColor)).ApplyState(((int)stateEnum));
		}
	}
}
