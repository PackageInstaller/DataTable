namespace VGame.YIUI.AnnouncementMain
{
	public abstract class AnnouncementMainPanelBase : BasePanel
	{
		public enum Eselectstateswitch
		{
			unSelect,
			Select
		}

		public const string PkgName = "AnnouncementMain";

		public const string ResName = "AnnouncementMainPanel";

		public const string ResLoadPath = "VGameUI/AnnouncementMain/Prefabs/AnnouncementMainPanel.prefab";

		public static string AnnounceDetailiItem = "VGameUI/AnnouncementMain/Prefabs/DependentRes/AnnounceDetailiItem.prefab";

		public static string AnnouncementListItem = "VGameUI/AnnouncementMain/Prefabs/DependentRes/AnnouncementListItem.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public RectTransform u_ComPanel_EmptyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPanel_AnnouncementRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public ScrollRect u_ComTxtListScrollRect { get; private set; }

		public RectTransform u_ComAnnouncementPictureViewRectTransform { get; private set; }

		public Image u_ComImg_DetailImage { get; private set; }

		public RectTransform u_ComAnnouncemenTxtViewRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComSelectstateswitch { get; private set; }

		public UIButton u_ComActivityAncButton { get; private set; }

		public UIStateBinder u_ComSelectstateswitch_1 { get; private set; }

		public UIButton u_ComGameAncButton { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventActivityNoticeItemClick { get; private set; }

		protected UIEventHandleP0 u_EventActivityNoticeItemClickHandle { get; private set; }

		public UIEventP0 u_EventGameNoticeItemClick { get; private set; }

		protected UIEventHandleP0 u_EventGameNoticeItemClickHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(AnnounceDetailiItem);
			lstRes.Add(AnnouncementListItem);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((AnnouncementMainPanelBase)(this)).u_ComPanel_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_EmptyRectTransform")));
			((AnnouncementMainPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((AnnouncementMainPanelBase)(this)).u_ComPanel_AnnouncementRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_AnnouncementRectTransform")));
			((AnnouncementMainPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((AnnouncementMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((AnnouncementMainPanelBase)(this)).u_ComTxtListScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComTxtListScrollRect")));
			((AnnouncementMainPanelBase)(this)).u_ComAnnouncementPictureViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAnnouncementPictureViewRectTransform")));
			((AnnouncementMainPanelBase)(this)).u_ComImg_DetailImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DetailImage")));
			((AnnouncementMainPanelBase)(this)).u_ComAnnouncemenTxtViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAnnouncemenTxtViewRectTransform")));
			((AnnouncementMainPanelBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((AnnouncementMainPanelBase)(this)).u_ComSelectstateswitch = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectstateswitch")));
			((AnnouncementMainPanelBase)(this)).u_ComActivityAncButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComActivityAncButton")));
			((AnnouncementMainPanelBase)(this)).u_ComSelectstateswitch_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectstateswitch_1")));
			((AnnouncementMainPanelBase)(this)).u_ComGameAncButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComGameAncButton")));
			((AnnouncementMainPanelBase)(this)).u_EventActivityNoticeItemClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventActivityNoticeItemClick")));
			((AnnouncementMainPanelBase)(this)).u_EventActivityNoticeItemClickHandle = (UIEventHandleP0)(((UIEventP0)(((AnnouncementMainPanelBase)(this)).u_EventActivityNoticeItemClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventActivityNoticeItemClickAction))));
			((AnnouncementMainPanelBase)(this)).u_EventGameNoticeItemClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventGameNoticeItemClick")));
			((AnnouncementMainPanelBase)(this)).u_EventGameNoticeItemClickHandle = (UIEventHandleP0)(((UIEventP0)(((AnnouncementMainPanelBase)(this)).u_EventGameNoticeItemClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventGameNoticeItemClickAction))));
			((AnnouncementMainPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((AnnouncementMainPanelBase)(this)).u_EventActivityNoticeItemClick)).Remove((UIEventHandleP0)(((AnnouncementMainPanelBase)(this)).u_EventActivityNoticeItemClickHandle));
			((UIEventP0)(((AnnouncementMainPanelBase)(this)).u_EventGameNoticeItemClick)).Remove((UIEventHandleP0)(((AnnouncementMainPanelBase)(this)).u_EventGameNoticeItemClickHandle));
		}

		protected virtual void OnEventActivityNoticeItemClickAction()
		{
		}

		protected virtual void OnEventGameNoticeItemClickAction()
		{
		}

		public virtual void ApplyStateselectstateswitch(Eselectstateswitch stateEnum)
		{
			((UIStateBinder)(((AnnouncementMainPanelBase)(this)).u_ComSelectstateswitch_1)).ApplyState(((int)stateEnum));
		}
	}
}
