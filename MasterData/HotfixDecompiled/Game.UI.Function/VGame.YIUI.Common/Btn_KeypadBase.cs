namespace VGame.YIUI.Common
{
	public abstract class Btn_KeypadBase : BaseComponent
	{
		public enum EBtnColor
		{
			State0_Black,
			State1_Yellow
		}

		public enum EBtnType
		{
			State0_Number,
			State1_Text,
			State2_BackSpace
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Keypad";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Keypad.prefab";

		public UIStateBinder u_ComBtn_KeypadUIStateBinder { get; private set; }

		public UIStateBinder u_ComBtn_KeypadUIStateBinder_1 { get; private set; }

		public UIDataValueString u_DataNum { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_KeypadBase)(this)).u_ComBtn_KeypadUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_KeypadUIStateBinder")));
			((Btn_KeypadBase)(this)).u_ComBtn_KeypadUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_KeypadUIStateBinder_1")));
			((Btn_KeypadBase)(this)).u_DataNum = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataNum")));
			((Btn_KeypadBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Btn_KeypadBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_KeypadBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_KeypadBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Btn_KeypadBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateBtnColor(EBtnColor stateEnum)
		{
			((UIStateBinder)(((Btn_KeypadBase)(this)).u_ComBtn_KeypadUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBtnType(EBtnType stateEnum)
		{
			((UIStateBinder)(((Btn_KeypadBase)(this)).u_ComBtn_KeypadUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
