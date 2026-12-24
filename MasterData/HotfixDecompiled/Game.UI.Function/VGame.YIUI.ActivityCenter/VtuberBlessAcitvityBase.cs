namespace VGame.YIUI.ActivityCenter
{
	public abstract class VtuberBlessAcitvityBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "VtuberBlessAcitvity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/VtuberBlessAcitvity.prefab";

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_HelpRectTransform { get; private set; }

		public TextMeshProUGUI u_ComYIUIText_NoRaycastTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickHelpBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickHelpBtnHandle { get; private set; }

		public UIEventP0 u_EventClickGotoBlessBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickGotoBlessBtnHandle { get; private set; }

		public UIEventP0 u_EventClickActivityTaskBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickActivityTaskBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((VtuberBlessAcitvityBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((VtuberBlessAcitvityBase)(this)).u_ComBtn_HelpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HelpRectTransform")));
			((VtuberBlessAcitvityBase)(this)).u_ComYIUIText_NoRaycastTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComYIUIText_NoRaycastTextMeshProUGUI")));
			((VtuberBlessAcitvityBase)(this)).u_EventClickHelpBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickHelpBtn")));
			((VtuberBlessAcitvityBase)(this)).u_EventClickHelpBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickHelpBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickHelpBtnAction))));
			((VtuberBlessAcitvityBase)(this)).u_EventClickGotoBlessBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickGotoBlessBtn")));
			((VtuberBlessAcitvityBase)(this)).u_EventClickGotoBlessBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickGotoBlessBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickGotoBlessBtnAction))));
			((VtuberBlessAcitvityBase)(this)).u_EventClickActivityTaskBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickActivityTaskBtn")));
			((VtuberBlessAcitvityBase)(this)).u_EventClickActivityTaskBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickActivityTaskBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickActivityTaskBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickHelpBtn)).Remove((UIEventHandleP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickHelpBtnHandle));
			((UIEventP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickGotoBlessBtn)).Remove((UIEventHandleP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickGotoBlessBtnHandle));
			((UIEventP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickActivityTaskBtn)).Remove((UIEventHandleP0)(((VtuberBlessAcitvityBase)(this)).u_EventClickActivityTaskBtnHandle));
		}

		protected virtual void OnEventClickHelpBtnAction()
		{
		}

		protected virtual void OnEventClickGotoBlessBtnAction()
		{
		}

		protected virtual void OnEventClickActivityTaskBtnAction()
		{
		}
	}
}
