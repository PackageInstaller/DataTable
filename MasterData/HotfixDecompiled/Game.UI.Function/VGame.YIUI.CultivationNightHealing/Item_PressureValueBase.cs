namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class Item_PressureValueBase : BaseComponent
	{
		public enum EValueMode
		{
			Default,
			Change
		}

		public enum EPressureStates
		{
			Low,
			Mid,
			High
		}

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "Item_PressureValue";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/Item_PressureValue.prefab";

		public UIStateBinder u_ComValueMode { get; private set; }

		public UIStateBinder u_ComPressureStates { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ReferenceValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PressureValueBase)(this)).u_ComValueMode = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComValueMode")));
			((Item_PressureValueBase)(this)).u_ComPressureStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPressureStates")));
			((Item_PressureValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_PressureValueBase)(this)).u_ComTxt_ReferenceValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ReferenceValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateValueMode(EValueMode stateEnum)
		{
			((UIStateBinder)(((Item_PressureValueBase)(this)).u_ComValueMode)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatePressureStates(EPressureStates stateEnum)
		{
			((UIStateBinder)(((Item_PressureValueBase)(this)).u_ComPressureStates)).ApplyState(((int)stateEnum));
		}
	}
}
