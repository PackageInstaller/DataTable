namespace VGame.YIUI.Common
{
	public abstract class Item_Keypad_InputFieldBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Keypad_InputField";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Keypad_InputField.prefab";

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIDataValueString u_DataNum { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Keypad_InputFieldBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Keypad_InputFieldBase)(this)).u_DataNum = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataNum")));
			((Item_Keypad_InputFieldBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_Keypad_InputFieldBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Keypad_InputFieldBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Keypad_InputFieldBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_Keypad_InputFieldBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
