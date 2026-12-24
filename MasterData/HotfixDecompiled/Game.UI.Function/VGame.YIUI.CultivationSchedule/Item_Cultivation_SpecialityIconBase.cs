namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_Cultivation_SpecialityIconBase : BaseComponent
	{
		public enum EStates2
		{
			active,
			whiteactive,
			inactive
		}

		public enum EStates1
		{
			active,
			inactive
		}

		public enum EIcon
		{
			sing,
			dance,
			game,
			talk
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_Cultivation_SpecialityIcon";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_Cultivation_SpecialityIcon.prefab";

		public UIStateBinder u_ComStates2 { get; private set; }

		public UIStateBinder u_ComStates1 { get; private set; }

		public UIStateBinder u_ComSpecialityTypeBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Cultivation_SpecialityIconBase)(this)).u_ComStates2 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStates2")));
			((Item_Cultivation_SpecialityIconBase)(this)).u_ComStates1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStates1")));
			((Item_Cultivation_SpecialityIconBase)(this)).u_ComSpecialityTypeBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSpecialityTypeBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateStates2(EStates2 stateEnum)
		{
			((UIStateBinder)(((Item_Cultivation_SpecialityIconBase)(this)).u_ComStates2)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateStates1(EStates1 stateEnum)
		{
			((UIStateBinder)(((Item_Cultivation_SpecialityIconBase)(this)).u_ComStates1)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIcon(EIcon stateEnum)
		{
			((UIStateBinder)(((Item_Cultivation_SpecialityIconBase)(this)).u_ComSpecialityTypeBinder)).ApplyState(((int)stateEnum));
		}
	}
}
