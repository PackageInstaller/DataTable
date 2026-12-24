namespace VGame.YIUI.ActivityCenter
{
	public abstract class SevenLogin2ActivityBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "SevenLogin2Activity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/SevenLogin2Activity.prefab";

		public UIAnimationAdapter u_ComSevenLoginReward_2UIAnimationAdapter { get; private set; }

		public RectTransform u_ComTxt_TimeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComGroup_ItemYIUIMatchUIElementSlot { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((SevenLogin2ActivityBase)(this)).u_ComSevenLoginReward_2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSevenLoginReward_2UIAnimationAdapter")));
			((SevenLogin2ActivityBase)(this)).u_ComTxt_TimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_TimeRectTransform")));
			((SevenLogin2ActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((SevenLogin2ActivityBase)(this)).u_ComTxt_TipTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipTextMeshProUGUI")));
			((SevenLogin2ActivityBase)(this)).u_ComGroup_ItemYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComGroup_ItemYIUIMatchUIElementSlot")));
			((SevenLogin2ActivityBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((SevenLogin2ActivityBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((SevenLogin2ActivityBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SevenLogin2ActivityBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((SevenLogin2ActivityBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
