namespace VGame.YIUI.ActivityCenter
{
	public abstract class DailyActivityBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "DailyActivity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DailyActivity.prefab";

		public UIAnimationAdapter u_ComDailyActivityUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_CopywritingTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public YIUIMultipleElementAnimEvent u_ComLoopScrollVerticalYIUIMultipleElementAnimEvent { get; private set; }

		public UIEventP0 u_EventHelp { get; private set; }

		protected UIEventHandleP0 u_EventHelpHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DailyActivityBase)(this)).u_ComDailyActivityUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDailyActivityUIAnimationAdapter")));
			((DailyActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((DailyActivityBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((DailyActivityBase)(this)).u_ComTxt_CopywritingTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CopywritingTextMeshProUGUI")));
			((DailyActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((DailyActivityBase)(this)).u_ComLoopScrollVerticalYIUIMultipleElementAnimEvent = (YIUIMultipleElementAnimEvent)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMultipleElementAnimEvent>((string)("u_ComLoopScrollVerticalYIUIMultipleElementAnimEvent")));
			((DailyActivityBase)(this)).u_EventHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHelp")));
			((DailyActivityBase)(this)).u_EventHelpHandle = (UIEventHandleP0)(((UIEventP0)(((DailyActivityBase)(this)).u_EventHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHelpAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DailyActivityBase)(this)).u_EventHelp)).Remove((UIEventHandleP0)(((DailyActivityBase)(this)).u_EventHelpHandle));
		}

		protected virtual void OnEventHelpAction()
		{
		}
	}
}
