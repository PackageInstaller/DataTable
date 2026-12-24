namespace VGame.YIUI.DebugPVECharacterForm
{
	public abstract class DebugPVECharacterFormPanelBase : BasePanel
	{
		public const string PkgName = "DebugPVECharacterForm";

		public const string ResName = "DebugPVECharacterFormPanel";

		public const string ResLoadPath = "VGameUI/DebugPVECharacterForm/Prefabs/DebugPVECharacterFormPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 150;

		public TextMeshProUGUI u_ComText_Slot1NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Slot2NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Slot3NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Slot4NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Slot1CurrentStatusTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Slot2CurrentStatusTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Slot3CurrentStatusTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Slot4CurrentStatusTextMeshProUGUI { get; private set; }

		public TMP_Dropdown u_ComDropdown_Slot1FormTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComDropdown_Slot2FormTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComDropdown_Slot3FormTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComDropdown_Slot4FormTMP_Dropdown { get; private set; }

		public UIButton u_ComButton_ConfirmUIButton { get; private set; }

		public UIButton u_ComButton_CloseUIButton { get; private set; }

		public UIEventP0 u_EventU_ComButton_ConfirmUIButton { get; private set; }

		protected UIEventHandleP0 u_EventU_ComButton_ConfirmUIButtonHandle { get; private set; }

		public UIEventP0 u_EventU_ComButton_CloseUIButton { get; private set; }

		protected UIEventHandleP0 u_EventU_ComButton_CloseUIButtonHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot1NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot1NameTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot2NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot2NameTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot3NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot3NameTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot4NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot4NameTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot1CurrentStatusTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot1CurrentStatusTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot2CurrentStatusTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot2CurrentStatusTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot3CurrentStatusTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot3CurrentStatusTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComText_Slot4CurrentStatusTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Slot4CurrentStatusTextMeshProUGUI")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot1FormTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_Slot1FormTMP_Dropdown")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot2FormTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_Slot2FormTMP_Dropdown")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot3FormTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_Slot3FormTMP_Dropdown")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComDropdown_Slot4FormTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_Slot4FormTMP_Dropdown")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComButton_ConfirmUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_ConfirmUIButton")));
			((DebugPVECharacterFormPanelBase)(this)).u_ComButton_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_CloseUIButton")));
			((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_ConfirmUIButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComButton_ConfirmUIButton")));
			((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_ConfirmUIButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_ConfirmUIButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComButton_ConfirmUIButtonAction))));
			((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_CloseUIButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComButton_CloseUIButton")));
			((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_CloseUIButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_CloseUIButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComButton_CloseUIButtonAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_ConfirmUIButton)).Remove((UIEventHandleP0)(((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_ConfirmUIButtonHandle));
			((UIEventP0)(((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_CloseUIButton)).Remove((UIEventHandleP0)(((DebugPVECharacterFormPanelBase)(this)).u_EventU_ComButton_CloseUIButtonHandle));
		}

		protected virtual void OnEventU_ComButton_ConfirmUIButtonAction()
		{
		}

		protected virtual void OnEventU_ComButton_CloseUIButtonAction()
		{
		}
	}
}
