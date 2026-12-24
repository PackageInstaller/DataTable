namespace VGame.YIUI.GMBatEdit
{
	public abstract class GMBatEditPanelBase : BasePanel
	{
		public const string PkgName = "GMBatEdit";

		public const string ResName = "GMBatEditPanel";

		public const string ResLoadPath = "VGameUI/GMBatEdit/Prefabs/GMBatEditPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 111;

		public TextMeshProUGUI u_ComText_Title { get; private set; }

		public TextMeshProUGUI u_ComText_LabelId { get; private set; }

		public TMP_InputField u_ComInput_Id { get; private set; }

		public TextMeshProUGUI u_ComText_LabelName { get; private set; }

		public TMP_InputField u_ComInput_Name { get; private set; }

		public TextMeshProUGUI u_ComText_LabelCmds { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVertical_Cmds { get; private set; }

		public UIButton u_ComButton_AddCmd { get; private set; }

		public UIButton u_ComButton_Cancel { get; private set; }

		public UIButton u_ComButton_Confirm { get; private set; }

		public UIEventP0 u_EventButton_AddCmd { get; private set; }

		protected UIEventHandleP0 u_EventButton_AddCmdHandle { get; private set; }

		public UIEventP0 u_EventButton_Cancel { get; private set; }

		protected UIEventHandleP0 u_EventButton_CancelHandle { get; private set; }

		public UIEventP0 u_EventButton_Confirm { get; private set; }

		protected UIEventHandleP0 u_EventButton_ConfirmHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((GMBatEditPanelBase)(this)).u_ComText_Title = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Title")));
			((GMBatEditPanelBase)(this)).u_ComText_LabelId = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LabelId")));
			((GMBatEditPanelBase)(this)).u_ComInput_Id = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_Id")));
			((GMBatEditPanelBase)(this)).u_ComText_LabelName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LabelName")));
			((GMBatEditPanelBase)(this)).u_ComInput_Name = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_Name")));
			((GMBatEditPanelBase)(this)).u_ComText_LabelCmds = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LabelCmds")));
			((GMBatEditPanelBase)(this)).u_ComLoopScrollVertical_Cmds = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVertical_Cmds")));
			((GMBatEditPanelBase)(this)).u_ComButton_AddCmd = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_AddCmd")));
			((GMBatEditPanelBase)(this)).u_ComButton_Cancel = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Cancel")));
			((GMBatEditPanelBase)(this)).u_ComButton_Confirm = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Confirm")));
			((GMBatEditPanelBase)(this)).u_EventButton_AddCmd = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_AddCmd")));
			((GMBatEditPanelBase)(this)).u_EventButton_AddCmdHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatEditPanelBase)(this)).u_EventButton_AddCmd)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_AddCmdAction))));
			((GMBatEditPanelBase)(this)).u_EventButton_Cancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Cancel")));
			((GMBatEditPanelBase)(this)).u_EventButton_CancelHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatEditPanelBase)(this)).u_EventButton_Cancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_CancelAction))));
			((GMBatEditPanelBase)(this)).u_EventButton_Confirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Confirm")));
			((GMBatEditPanelBase)(this)).u_EventButton_ConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatEditPanelBase)(this)).u_EventButton_Confirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_ConfirmAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((GMBatEditPanelBase)(this)).u_EventButton_AddCmd)).Remove((UIEventHandleP0)(((GMBatEditPanelBase)(this)).u_EventButton_AddCmdHandle));
			((UIEventP0)(((GMBatEditPanelBase)(this)).u_EventButton_Cancel)).Remove((UIEventHandleP0)(((GMBatEditPanelBase)(this)).u_EventButton_CancelHandle));
			((UIEventP0)(((GMBatEditPanelBase)(this)).u_EventButton_Confirm)).Remove((UIEventHandleP0)(((GMBatEditPanelBase)(this)).u_EventButton_ConfirmHandle));
		}

		protected virtual void OnEventButton_AddCmdAction()
		{
		}

		protected virtual void OnEventButton_CancelAction()
		{
		}

		protected virtual void OnEventButton_ConfirmAction()
		{
		}
	}
}
