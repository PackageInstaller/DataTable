namespace VGame.YIUI.CultivateJumpSchedule
{
	public abstract class CultivateJumpSchedulePanelBase : BasePanel
	{
		public const string PkgName = "CultivateJumpSchedule";

		public const string ResName = "CultivateJumpSchedulePanel";

		public const string ResLoadPath = "VGameUI/CultivateJumpSchedule/Prefabs/CultivateJumpSchedulePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Add((1043016105), (-1043015955));

		public TextMeshProUGUI u_ComText_CurrentScheduleId { get; private set; }

		public TextMeshProUGUI u_ComText_CurrentStage { get; private set; }

		public TMP_InputField u_ComInput_TargetScheduleId { get; private set; }

		public TMP_Dropdown u_ComDropdown_TargetStage { get; private set; }

		public UIButton u_ComButton_Cancel { get; private set; }

		public UIButton u_ComButton_Confirm { get; private set; }

		public UIButton u_ComButton_Close { get; private set; }

		public UIEventP0 u_EventButton_Cancel { get; private set; }

		protected UIEventHandleP0 u_EventButton_CancelHandle { get; private set; }

		public UIEventP0 u_EventButton_Confirm { get; private set; }

		protected UIEventHandleP0 u_EventButton_ConfirmHandle { get; private set; }

		public UIEventP0 u_EventButton_Close { get; private set; }

		protected UIEventHandleP0 u_EventButton_CloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CultivateJumpSchedulePanelBase)(this)).u_ComText_CurrentScheduleId = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_CurrentScheduleId")));
			((CultivateJumpSchedulePanelBase)(this)).u_ComText_CurrentStage = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_CurrentStage")));
			((CultivateJumpSchedulePanelBase)(this)).u_ComInput_TargetScheduleId = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_TargetScheduleId")));
			((CultivateJumpSchedulePanelBase)(this)).u_ComDropdown_TargetStage = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_TargetStage")));
			((CultivateJumpSchedulePanelBase)(this)).u_ComButton_Cancel = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Cancel")));
			((CultivateJumpSchedulePanelBase)(this)).u_ComButton_Confirm = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Confirm")));
			((CultivateJumpSchedulePanelBase)(this)).u_ComButton_Close = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Close")));
			((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Cancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Cancel")));
			((CultivateJumpSchedulePanelBase)(this)).u_EventButton_CancelHandle = (UIEventHandleP0)(((UIEventP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Cancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_CancelAction))));
			((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Confirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Confirm")));
			((CultivateJumpSchedulePanelBase)(this)).u_EventButton_ConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Confirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_ConfirmAction))));
			((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Close = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Close")));
			((CultivateJumpSchedulePanelBase)(this)).u_EventButton_CloseHandle = (UIEventHandleP0)(((UIEventP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Close)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_CloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Cancel)).Remove((UIEventHandleP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_CancelHandle));
			((UIEventP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Confirm)).Remove((UIEventHandleP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_ConfirmHandle));
			((UIEventP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_Close)).Remove((UIEventHandleP0)(((CultivateJumpSchedulePanelBase)(this)).u_EventButton_CloseHandle));
		}

		protected virtual void OnEventButton_CancelAction()
		{
		}

		protected virtual void OnEventButton_ConfirmAction()
		{
		}

		protected virtual void OnEventButton_CloseAction()
		{
		}
	}
}
