namespace VGame.YIUI.GMBat
{
	public abstract class GMBatPanelBase : BasePanel
	{
		public const string PkgName = "GMBat";

		public const string ResName = "GMBatPanel";

		public const string ResLoadPath = "VGameUI/GMBat/Prefabs/GMBatPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 110;

		public TextMeshProUGUI u_ComText_Title { get; private set; }

		public TMP_InputField u_ComInput_Search { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVertical_Items { get; private set; }

		public UIButton u_ComButton_Add { get; private set; }

		public UIButton u_ComButton_Close { get; private set; }

		public UIEventP0 u_EventButton_Add { get; private set; }

		protected UIEventHandleP0 u_EventButton_AddHandle { get; private set; }

		public UIEventP0 u_EventButton_Close { get; private set; }

		protected UIEventHandleP0 u_EventButton_CloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((GMBatPanelBase)(this)).u_ComText_Title = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Title")));
			((GMBatPanelBase)(this)).u_ComInput_Search = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_Search")));
			((GMBatPanelBase)(this)).u_ComLoopScrollVertical_Items = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVertical_Items")));
			((GMBatPanelBase)(this)).u_ComButton_Add = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Add")));
			((GMBatPanelBase)(this)).u_ComButton_Close = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Close")));
			((GMBatPanelBase)(this)).u_EventButton_Add = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Add")));
			((GMBatPanelBase)(this)).u_EventButton_AddHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatPanelBase)(this)).u_EventButton_Add)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_AddAction))));
			((GMBatPanelBase)(this)).u_EventButton_Close = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Close")));
			((GMBatPanelBase)(this)).u_EventButton_CloseHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatPanelBase)(this)).u_EventButton_Close)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_CloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((GMBatPanelBase)(this)).u_EventButton_Add)).Remove((UIEventHandleP0)(((GMBatPanelBase)(this)).u_EventButton_AddHandle));
			((UIEventP0)(((GMBatPanelBase)(this)).u_EventButton_Close)).Remove((UIEventHandleP0)(((GMBatPanelBase)(this)).u_EventButton_CloseHandle));
		}

		protected virtual void OnEventButton_AddAction()
		{
		}

		protected virtual void OnEventButton_CloseAction()
		{
		}
	}
}
