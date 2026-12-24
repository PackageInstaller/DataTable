namespace VGame.YIUI.StoryVarMonitorPanel
{
	public abstract class StoryVarMonitorPanelPanelBase : BasePanel
	{
		public const string PkgName = "StoryVarMonitorPanel";

		public const string ResName = "StoryVarMonitorPanelPanel";

		public const string ResLoadPath = "VGameUI/StoryVarMonitorPanel/Prefabs/StoryVarMonitorPanelPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Add((-171522565), (171522685));

		protected override float CachePanelTime => -649406715;

		public UIButton u_ComFloatBtn { get; private set; }

		public UIButton u_ComMonitorContent { get; private set; }

		public TextMeshProUGUI u_ComText_ErrorTip { get; private set; }

		public TMP_InputField u_ComInput_VarName { get; private set; }

		public UIButton u_ComButton_AddToList { get; private set; }

		public TMP_Dropdown u_ComDropdown_VarName { get; private set; }

		public UIButton u_ComContent_TableContent { get; private set; }

		public UIEventP0 u_EventButton_AddToList { get; private set; }

		protected UIEventHandleP0 u_EventButton_AddToListHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((StoryVarMonitorPanelPanelBase)(this)).u_ComFloatBtn = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComFloatBtn")));
			((StoryVarMonitorPanelPanelBase)(this)).u_ComMonitorContent = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMonitorContent")));
			((StoryVarMonitorPanelPanelBase)(this)).u_ComText_ErrorTip = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ErrorTip")));
			((StoryVarMonitorPanelPanelBase)(this)).u_ComInput_VarName = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_VarName")));
			((StoryVarMonitorPanelPanelBase)(this)).u_ComButton_AddToList = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_AddToList")));
			((StoryVarMonitorPanelPanelBase)(this)).u_ComDropdown_VarName = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComDropdown_VarName")));
			((StoryVarMonitorPanelPanelBase)(this)).u_ComContent_TableContent = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComContent_TableContent")));
			((StoryVarMonitorPanelPanelBase)(this)).u_EventButton_AddToList = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_AddToList")));
			((StoryVarMonitorPanelPanelBase)(this)).u_EventButton_AddToListHandle = (UIEventHandleP0)(((UIEventP0)(((StoryVarMonitorPanelPanelBase)(this)).u_EventButton_AddToList)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_AddToListAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((StoryVarMonitorPanelPanelBase)(this)).u_EventButton_AddToList)).Remove((UIEventHandleP0)(((StoryVarMonitorPanelPanelBase)(this)).u_EventButton_AddToListHandle));
		}

		protected virtual void OnEventButton_AddToListAction()
		{
		}
	}
}
