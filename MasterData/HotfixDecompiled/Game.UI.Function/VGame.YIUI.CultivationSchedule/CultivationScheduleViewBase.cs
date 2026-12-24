namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationScheduleViewBase : BaseView
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationScheduleView";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/CultivationScheduleView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCloseSubPopRectTransform { get; private set; }

		public UIButton u_ComCloseSubPopUIButton { get; private set; }

		public RectTransform u_ComTopOptionsRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComTopOptionsLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public ContentSizeFitter u_ComContentContentSizeFitter { get; private set; }

		public RectTransform u_ComSubOptions_1RectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComSubOptions_1LoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComSubOptions_2RectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComSubOptions_2LoopVerticalScrollRect { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_MainYIUIPrefabSlot { get; private set; }

		public UIButton u_ComBtn_HostUIButton { get; private set; }

		public Item_Btn_Host u_UIBtn_Host { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationScheduleViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CultivationScheduleViewBase)(this)).u_ComCloseSubPopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCloseSubPopRectTransform")));
			((CultivationScheduleViewBase)(this)).u_ComCloseSubPopUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseSubPopUIButton")));
			((CultivationScheduleViewBase)(this)).u_ComTopOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTopOptionsRectTransform")));
			((CultivationScheduleViewBase)(this)).u_ComTopOptionsLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComTopOptionsLoopVerticalScrollRect")));
			((CultivationScheduleViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((CultivationScheduleViewBase)(this)).u_ComContentContentSizeFitter = (ContentSizeFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ContentSizeFitter>((string)("u_ComContentContentSizeFitter")));
			((CultivationScheduleViewBase)(this)).u_ComSubOptions_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSubOptions_1RectTransform")));
			((CultivationScheduleViewBase)(this)).u_ComSubOptions_1LoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComSubOptions_1LoopVerticalScrollRect")));
			((CultivationScheduleViewBase)(this)).u_ComSubOptions_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSubOptions_2RectTransform")));
			((CultivationScheduleViewBase)(this)).u_ComSubOptions_2LoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComSubOptions_2LoopVerticalScrollRect")));
			((CultivationScheduleViewBase)(this)).u_ComSlot_Btn_MainYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_MainYIUIPrefabSlot")));
			((CultivationScheduleViewBase)(this)).u_ComBtn_HostUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HostUIButton")));
			((CultivationScheduleViewBase)(this)).u_UIBtn_Host = (Item_Btn_Host)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Btn_Host>((string)("Btn_Host")));
			((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Big>((RectTransform)(((CultivationScheduleViewBase)(this)).u_ComSlot_Btn_MainYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Big"), (UIBase)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big));
			((CultivationScheduleViewBase)(this)).u_ComSlot_Btn_MainYIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big;
			((UIBase)(((CultivationScheduleViewBase)(this)).u_UIBtn_Common_Big)).SetState((StateBindTreeNode)(((CultivationScheduleViewBase)(this)).u_ComSlot_Btn_MainYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
