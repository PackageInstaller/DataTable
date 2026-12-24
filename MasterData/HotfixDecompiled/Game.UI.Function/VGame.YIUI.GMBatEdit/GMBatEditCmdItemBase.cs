namespace VGame.YIUI.GMBatEdit
{
	public abstract class GMBatEditCmdItemBase : BaseComponent
	{
		public const string PkgName = "GMBatEdit";

		public const string ResName = "GMBatEditCmdItem";

		public const string ResLoadPath = "VGameUI/GMBatEdit/Prefabs/GMBatEditCmdItem.prefab";

		public TMP_InputField u_ComInput_Text { get; private set; }

		public UIButton u_ComButton_Delete { get; private set; }

		public UIEventP0 u_EventButton_Delete { get; private set; }

		protected UIEventHandleP0 u_EventButton_DeleteHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((GMBatEditCmdItemBase)(this)).u_ComInput_Text = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_Text")));
			((GMBatEditCmdItemBase)(this)).u_ComButton_Delete = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Delete")));
			((GMBatEditCmdItemBase)(this)).u_EventButton_Delete = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Delete")));
			((GMBatEditCmdItemBase)(this)).u_EventButton_DeleteHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatEditCmdItemBase)(this)).u_EventButton_Delete)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_DeleteAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((GMBatEditCmdItemBase)(this)).u_EventButton_Delete)).Remove((UIEventHandleP0)(((GMBatEditCmdItemBase)(this)).u_EventButton_DeleteHandle));
		}

		protected virtual void OnEventButton_DeleteAction()
		{
		}
	}
}
