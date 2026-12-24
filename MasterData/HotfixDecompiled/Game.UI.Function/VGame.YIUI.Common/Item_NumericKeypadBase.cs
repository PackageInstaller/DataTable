namespace VGame.YIUI.Common
{
	public abstract class Item_NumericKeypadBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_NumericKeypad";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_NumericKeypad.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI { get; private set; }

		public Item_Keypad_InputField u_UIItem_Keypad_InputField { get; private set; }

		public Item_Keypad_InputField u_UIItem_Keypad_InputField_1 { get; private set; }

		public Item_Keypad_InputField u_UIItem_Keypad_InputField_2 { get; private set; }

		public Item_Keypad_InputField u_UIItem_Keypad_InputField_3 { get; private set; }

		public Item_Keypad_InputField u_UIItem_Keypad_InputField_4 { get; private set; }

		public Item_Keypad_InputField u_UIItem_Keypad_InputField_5 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_1 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_2 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_3 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_4 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_5 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_6 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_7 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_8 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_9 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_10 { get; private set; }

		public Btn_Keypad u_UIBtn_Keypad_11 { get; private set; }

		public Btn_Keypad u_UIBtn_Copy { get; private set; }

		public List<Item_Keypad_InputField> Item_Keypad_InputFieldList { get; private set; }

		public List<Btn_Keypad> Btn_KeypadList { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NumericKeypadBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_NumericKeypadBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_NumericKeypadBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI")));
			((Item_NumericKeypadBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Item_NumericKeypadBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Item_NumericKeypadBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField = (Item_Keypad_InputField)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Keypad_InputField>((string)("Item_Keypad_InputField")));
			((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_1 = (Item_Keypad_InputField)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Keypad_InputField>((string)("Item_Keypad_InputField_1")));
			((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_2 = (Item_Keypad_InputField)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Keypad_InputField>((string)("Item_Keypad_InputField_2")));
			((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_3 = (Item_Keypad_InputField)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Keypad_InputField>((string)("Item_Keypad_InputField_3")));
			((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_4 = (Item_Keypad_InputField)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Keypad_InputField>((string)("Item_Keypad_InputField_4")));
			((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_5 = (Item_Keypad_InputField)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Keypad_InputField>((string)("Item_Keypad_InputField_5")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_1 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_1")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_2 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_2")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_3 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_3")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_4 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_4")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_5 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_5")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_6 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_6")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_7 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_7")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_8 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_8")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_9 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_9")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_10 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_10")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_11 = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Keypad_11")));
			((Item_NumericKeypadBase)(this)).u_UIBtn_Copy = (Btn_Keypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Keypad>((string)("Btn_Copy")));
			((Item_NumericKeypadBase)(this)).Item_Keypad_InputFieldList = (List<Item_Keypad_InputField>)(new List<Item_Keypad_InputField>(6)
			{
				((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField,
				((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_1,
				((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_2,
				((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_3,
				((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_4,
				((Item_NumericKeypadBase)(this)).u_UIItem_Keypad_InputField_5
			});
			((Item_NumericKeypadBase)(this)).Btn_KeypadList = (List<Btn_Keypad>)(new List<Btn_Keypad>(13)
			{
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_1,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_2,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_3,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_4,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_5,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_6,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_7,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_8,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_9,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_10,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Keypad_11,
				((Item_NumericKeypadBase)(this)).u_UIBtn_Copy
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_NumericKeypadBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Item_NumericKeypadBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
