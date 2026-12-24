namespace VGame.YIUI.StoryEntryDemo
{
	public abstract class StoryEntryDemoPanelBase : BasePanel
	{
		public const string PkgName = "StoryEntryDemo";

		public const string ResName = "StoryEntryDemoPanel";

		public const string ResLoadPath = "VGameUI/StoryEntryDemo/Prefabs/StoryEntryDemoPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public TMP_InputField u_ComInputFieldTMPTMP_InputField { get; private set; }

		public TMP_InputField u_ComInputFieldTMPTMP_InputField_1 { get; private set; }

		public Toggle u_ComToggleToggle { get; private set; }

		public UIButton u_ComButtonUIButton { get; private set; }

		public TMP_Dropdown u_ComDropdownTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComDropdownTMP_Dropdown_1 { get; private set; }

		public TMP_Dropdown u_ComDropdownTMP_Dropdown_2 { get; private set; }

		public TMP_Dropdown u_ComDropdownTMP_Dropdown_3 { get; private set; }

		public RectTransform u_ComCharacterInfoPanelRectTransform { get; private set; }

		public UIEventBindClick u_ComCharacterInfoPanelUIEventBindClick { get; private set; }

		public TMP_Dropdown u_ComDropdown_1stateTMP_Dropdown { get; private set; }

		public TMP_InputField u_ComInput_1PressureTMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_1Relation1TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_1Relation2TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_1Relation3TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_1Relation4TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_1stateTMP_InputField { get; private set; }

		public TMP_Dropdown u_ComDropdown_2stateTMP_Dropdown { get; private set; }

		public TMP_InputField u_ComInput_2PressureTMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_2Relation1TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_2Relation2TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_2Relation3TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_2Relation4TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_2stateTMP_InputField { get; private set; }

		public TMP_Dropdown u_ComDropdown_3stateTMP_Dropdown { get; private set; }

		public TMP_InputField u_ComInput_3PressureTMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_3Relation1TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_3Relation2TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_3Relation3TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_3Relation4TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_3stateTMP_InputField { get; private set; }

		public TMP_Dropdown u_ComDropdown_4stateTMP_Dropdown { get; private set; }

		public TMP_InputField u_ComInput_4PressureTMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_4Relation1TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_4Relation2TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_4Relation3TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_4Relation4TMP_InputField { get; private set; }

		public TMP_InputField u_ComInput_4stateTMP_InputField { get; private set; }

		public TMP_InputField u_ComCompeteResultTMPTMP_InputField { get; private set; }

		public TMP_InputField u_ComCompeteCharTMPTMP_InputField { get; private set; }

		public TMP_InputField u_ComScheduleIDTMPTMP_InputField { get; private set; }

		public TMP_Dropdown u_ComDropdown_ScheduleStageTMP_Dropdown { get; private set; }

		public TMP_InputField u_ComWeatherIDTMP_InputField { get; private set; }

		public TMP_InputField u_ComAssistCardIdTMPTMP_InputField { get; private set; }

		public TMP_InputField u_ComRandomChoicesTMP_InputField { get; private set; }

		public UIEventP0 u_EventClickComfire { get; private set; }

		protected UIEventHandleP0 u_EventClickComfireHandle { get; private set; }

		public UIEventP0 u_EventOnBtn10100101Click { get; private set; }

		protected UIEventHandleP0 u_EventOnBtn10100101ClickHandle { get; private set; }

		public UIEventP0 u_EventOnBtn10100201Click { get; private set; }

		protected UIEventHandleP0 u_EventOnBtn10100201ClickHandle { get; private set; }

		public UIEventP0 u_EventOnBtn10100301Click { get; private set; }

		protected UIEventHandleP0 u_EventOnBtn10100301ClickHandle { get; private set; }

		public UIEventP0 u_EventClearPhoneData { get; private set; }

		protected UIEventHandleP0 u_EventClearPhoneDataHandle { get; private set; }

		public UIEventP0 u_EventOpenCharInfoPanel { get; private set; }

		protected UIEventHandleP0 u_EventOpenCharInfoPanelHandle { get; private set; }

		public UIEventP0 u_EventCloseCharInfoPanel { get; private set; }

		protected UIEventHandleP0 u_EventCloseCharInfoPanelHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInputFieldTMPTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInputFieldTMPTMP_InputField_1 = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInputFieldTMPTMP_InputField_1")));
			((StoryEntryDemoPanelBase)(this)).u_ComToggleToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComToggleToggle")));
			((StoryEntryDemoPanelBase)(this)).u_ComButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonUIButton")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdownTMP_Dropdown")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown_1 = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdownTMP_Dropdown_1")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown_2 = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdownTMP_Dropdown_2")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdownTMP_Dropdown_3 = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdownTMP_Dropdown_3")));
			((StoryEntryDemoPanelBase)(this)).u_ComCharacterInfoPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCharacterInfoPanelRectTransform")));
			((StoryEntryDemoPanelBase)(this)).u_ComCharacterInfoPanelUIEventBindClick = (UIEventBindClick)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIEventBindClick>((string)("u_ComCharacterInfoPanelUIEventBindClick")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdown_1stateTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_1stateTMP_Dropdown")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_1PressureTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_1PressureTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation1TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_1Relation1TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation2TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_1Relation2TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation3TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_1Relation3TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_1Relation4TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_1Relation4TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_1stateTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_1stateTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdown_2stateTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_2stateTMP_Dropdown")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_2PressureTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_2PressureTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation1TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_2Relation1TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation2TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_2Relation2TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation3TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_2Relation3TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_2Relation4TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_2Relation4TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_2stateTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_2stateTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdown_3stateTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_3stateTMP_Dropdown")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_3PressureTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_3PressureTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation1TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_3Relation1TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation2TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_3Relation2TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation3TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_3Relation3TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_3Relation4TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_3Relation4TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_3stateTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_3stateTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdown_4stateTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_4stateTMP_Dropdown")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_4PressureTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_4PressureTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation1TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_4Relation1TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation2TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_4Relation2TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation3TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_4Relation3TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_4Relation4TMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_4Relation4TMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComInput_4stateTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_4stateTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComCompeteResultTMPTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComCompeteResultTMPTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComCompeteCharTMPTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComCompeteCharTMPTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComScheduleIDTMPTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComScheduleIDTMPTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComDropdown_ScheduleStageTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_ScheduleStageTMP_Dropdown")));
			((StoryEntryDemoPanelBase)(this)).u_ComWeatherIDTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComWeatherIDTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComAssistCardIdTMPTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComAssistCardIdTMPTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_ComRandomChoicesTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComRandomChoicesTMP_InputField")));
			((StoryEntryDemoPanelBase)(this)).u_EventClickComfire = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickComfire")));
			((StoryEntryDemoPanelBase)(this)).u_EventClickComfireHandle = (UIEventHandleP0)(((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventClickComfire)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickComfireAction))));
			((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100101Click = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnBtn10100101Click")));
			((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100101ClickHandle = (UIEventHandleP0)(((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100101Click)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnBtn10100101ClickAction))));
			((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100201Click = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnBtn10100201Click")));
			((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100201ClickHandle = (UIEventHandleP0)(((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100201Click)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnBtn10100201ClickAction))));
			((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100301Click = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnBtn10100301Click")));
			((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100301ClickHandle = (UIEventHandleP0)(((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100301Click)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnBtn10100301ClickAction))));
			((StoryEntryDemoPanelBase)(this)).u_EventClearPhoneData = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClearPhoneData")));
			((StoryEntryDemoPanelBase)(this)).u_EventClearPhoneDataHandle = (UIEventHandleP0)(((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventClearPhoneData)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClearPhoneDataAction))));
			((StoryEntryDemoPanelBase)(this)).u_EventOpenCharInfoPanel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenCharInfoPanel")));
			((StoryEntryDemoPanelBase)(this)).u_EventOpenCharInfoPanelHandle = (UIEventHandleP0)(((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOpenCharInfoPanel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenCharInfoPanelAction))));
			((StoryEntryDemoPanelBase)(this)).u_EventCloseCharInfoPanel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseCharInfoPanel")));
			((StoryEntryDemoPanelBase)(this)).u_EventCloseCharInfoPanelHandle = (UIEventHandleP0)(((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventCloseCharInfoPanel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseCharInfoPanelAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventClickComfire)).Remove((UIEventHandleP0)(((StoryEntryDemoPanelBase)(this)).u_EventClickComfireHandle));
			((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100101Click)).Remove((UIEventHandleP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100101ClickHandle));
			((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100201Click)).Remove((UIEventHandleP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100201ClickHandle));
			((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100301Click)).Remove((UIEventHandleP0)(((StoryEntryDemoPanelBase)(this)).u_EventOnBtn10100301ClickHandle));
			((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventClearPhoneData)).Remove((UIEventHandleP0)(((StoryEntryDemoPanelBase)(this)).u_EventClearPhoneDataHandle));
			((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventOpenCharInfoPanel)).Remove((UIEventHandleP0)(((StoryEntryDemoPanelBase)(this)).u_EventOpenCharInfoPanelHandle));
			((UIEventP0)(((StoryEntryDemoPanelBase)(this)).u_EventCloseCharInfoPanel)).Remove((UIEventHandleP0)(((StoryEntryDemoPanelBase)(this)).u_EventCloseCharInfoPanelHandle));
		}

		protected virtual void OnEventClickComfireAction()
		{
		}

		protected virtual void OnEventOnBtn10100101ClickAction()
		{
		}

		protected virtual void OnEventOnBtn10100201ClickAction()
		{
		}

		protected virtual void OnEventOnBtn10100301ClickAction()
		{
		}

		protected virtual void OnEventClearPhoneDataAction()
		{
		}

		protected virtual void OnEventOpenCharInfoPanelAction()
		{
		}

		protected virtual void OnEventCloseCharInfoPanelAction()
		{
		}
	}
}
