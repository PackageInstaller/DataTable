namespace VGame.YIUI.GMBat
{
	public abstract class GMBatItemBase : BaseComponent
	{
		public const string PkgName = "GMBat";

		public const string ResName = "GMBatItem";

		public const string ResLoadPath = "VGameUI/GMBat/Prefabs/GMBatItem.prefab";

		public TextMeshProUGUI u_ComText_Id { get; private set; }

		public UIButton u_ComButton_Cmd { get; private set; }

		public UIButton u_ComButton_Edit { get; private set; }

		public UIButton u_ComButton_Delete { get; private set; }

		public UIButton u_ComButton_Copy { get; private set; }

		public UIButton u_ComButton_Pin { get; private set; }

		public UIEventP0 u_EventButton_Cmd { get; private set; }

		protected UIEventHandleP0 u_EventButton_CmdHandle { get; private set; }

		public UIEventP0 u_EventButton_Edit { get; private set; }

		protected UIEventHandleP0 u_EventButton_EditHandle { get; private set; }

		public UIEventP0 u_EventButton_Delete { get; private set; }

		protected UIEventHandleP0 u_EventButton_DeleteHandle { get; private set; }

		public UIEventP0 u_EventButton_Copy { get; private set; }

		protected UIEventHandleP0 u_EventButton_CopyHandle { get; private set; }

		public UIEventP0 u_EventButton_Pin { get; private set; }

		protected UIEventHandleP0 u_EventButton_PinHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((GMBatItemBase)(this)).u_ComText_Id = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Id")));
			((GMBatItemBase)(this)).u_ComButton_Cmd = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Cmd")));
			((GMBatItemBase)(this)).u_ComButton_Edit = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Edit")));
			((GMBatItemBase)(this)).u_ComButton_Delete = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Delete")));
			((GMBatItemBase)(this)).u_ComButton_Copy = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Copy")));
			((GMBatItemBase)(this)).u_ComButton_Pin = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_Pin")));
			((GMBatItemBase)(this)).u_EventButton_Cmd = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Cmd")));
			((GMBatItemBase)(this)).u_EventButton_CmdHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Cmd)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_CmdAction))));
			((GMBatItemBase)(this)).u_EventButton_Edit = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Edit")));
			((GMBatItemBase)(this)).u_EventButton_EditHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Edit)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_EditAction))));
			((GMBatItemBase)(this)).u_EventButton_Delete = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Delete")));
			((GMBatItemBase)(this)).u_EventButton_DeleteHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Delete)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_DeleteAction))));
			((GMBatItemBase)(this)).u_EventButton_Copy = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Copy")));
			((GMBatItemBase)(this)).u_EventButton_CopyHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Copy)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_CopyAction))));
			((GMBatItemBase)(this)).u_EventButton_Pin = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventButton_Pin")));
			((GMBatItemBase)(this)).u_EventButton_PinHandle = (UIEventHandleP0)(((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Pin)).Add((UIEventDelegate)(new UIEventDelegate(OnEventButton_PinAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Cmd)).Remove((UIEventHandleP0)(((GMBatItemBase)(this)).u_EventButton_CmdHandle));
			((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Edit)).Remove((UIEventHandleP0)(((GMBatItemBase)(this)).u_EventButton_EditHandle));
			((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Delete)).Remove((UIEventHandleP0)(((GMBatItemBase)(this)).u_EventButton_DeleteHandle));
			((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Copy)).Remove((UIEventHandleP0)(((GMBatItemBase)(this)).u_EventButton_CopyHandle));
			((UIEventP0)(((GMBatItemBase)(this)).u_EventButton_Pin)).Remove((UIEventHandleP0)(((GMBatItemBase)(this)).u_EventButton_PinHandle));
		}

		protected virtual void OnEventButton_CmdAction()
		{
		}

		protected virtual void OnEventButton_EditAction()
		{
		}

		protected virtual void OnEventButton_DeleteAction()
		{
		}

		protected virtual void OnEventButton_CopyAction()
		{
		}

		protected virtual void OnEventButton_PinAction()
		{
		}
	}
}
