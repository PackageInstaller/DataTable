namespace VGame.YIUI.ActivityCenter
{
	public abstract class VtuberBlessActivityBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "VtuberBlessActivity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/VtuberBlessActivity.prefab";

		public UIAnimationAdapter u_ComVtuberBlessActivityUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_HelpRectTransform { get; private set; }

		public VGameRedDotBindSingle u_ComRedDotVGameRedDotBindSingle { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClickHelpBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickHelpBtnHandle { get; private set; }

		public UIEventP0 u_EventClickGotoBlessBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickGotoBlessBtnHandle { get; private set; }

		public UIEventP0 u_EventClickActivityTaskBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickActivityTaskBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((VtuberBlessActivityBase)(this)).u_ComVtuberBlessActivityUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComVtuberBlessActivityUIAnimationAdapter")));
			((VtuberBlessActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((VtuberBlessActivityBase)(this)).u_ComBtn_HelpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HelpRectTransform")));
			((VtuberBlessActivityBase)(this)).u_ComRedDotVGameRedDotBindSingle = (VGameRedDotBindSingle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindSingle>((string)("u_ComRedDotVGameRedDotBindSingle")));
			((VtuberBlessActivityBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((VtuberBlessActivityBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((VtuberBlessActivityBase)(this)).u_EventClickHelpBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickHelpBtn")));
			((VtuberBlessActivityBase)(this)).u_EventClickHelpBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessActivityBase)(this)).u_EventClickHelpBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickHelpBtnAction))));
			((VtuberBlessActivityBase)(this)).u_EventClickGotoBlessBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickGotoBlessBtn")));
			((VtuberBlessActivityBase)(this)).u_EventClickGotoBlessBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessActivityBase)(this)).u_EventClickGotoBlessBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickGotoBlessBtnAction))));
			((VtuberBlessActivityBase)(this)).u_EventClickActivityTaskBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickActivityTaskBtn")));
			((VtuberBlessActivityBase)(this)).u_EventClickActivityTaskBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessActivityBase)(this)).u_EventClickActivityTaskBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickActivityTaskBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((VtuberBlessActivityBase)(this)).u_EventClickHelpBtn)).Remove((UIEventHandleP0)(((VtuberBlessActivityBase)(this)).u_EventClickHelpBtnHandle));
			((UIEventP0)(((VtuberBlessActivityBase)(this)).u_EventClickGotoBlessBtn)).Remove((UIEventHandleP0)(((VtuberBlessActivityBase)(this)).u_EventClickGotoBlessBtnHandle));
			((UIEventP0)(((VtuberBlessActivityBase)(this)).u_EventClickActivityTaskBtn)).Remove((UIEventHandleP0)(((VtuberBlessActivityBase)(this)).u_EventClickActivityTaskBtnHandle));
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
