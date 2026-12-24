namespace VGame.YIUI.PVPTreasureChest
{
	public abstract class PVPTreasureChestPanelBase : BasePanel
	{
		public enum ETicketState
		{
			Tickets,
			NoTickets
		}

		public const string PkgName = "PVPTreasureChest";

		public const string ResName = "PVPTreasureChestPanel";

		public const string ResLoadPath = "VGameUI/PVPTreasureChest/Prefabs/PVPTreasureChestPanel.prefab";

		public static string Item_BoxProgress = "VGameUI/PVPTreasureChest/Prefabs/DependentRes/Item_BoxProgress.prefab";

		public static string Item_BoxSettlement = "VGameUI/PVPTreasureChest/Prefabs/DependentRes/Item_BoxSettlement.prefab";

		public static string Item_CommonItem_Num = "VGameUI/PVPTreasureChest/Prefabs/DependentRes/Item_CommonItem_Num.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComPVPTreasureChestPanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComTicketState { get; private set; }

		public RectTransform u_ComBtn_PreviewRectTransform { get; private set; }

		public RectTransform u_ComTitleRectTransform { get; private set; }

		public RectTransform u_ComBtn_helpRectTransform { get; private set; }

		public RectTransform u_ComProgressRectTransform { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public RawImage u_ComVX_RingRawImage { get; private set; }

		public Transform u_ComVX_RenderSpaceTransform { get; private set; }

		public Camera u_ComVX_ShowCameraCamera { get; private set; }

		public Image u_ComVX_RingFrontImage { get; private set; }

		public UnityEngine.Animation u_ComUI_VX_Ring_EffectAnimation { get; private set; }

		public Btn_Battle_Back u_UIBtn_Battle_Back { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Core { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Confirm { get; private set; }

		public List<Btn_Battle_CommonBig> Btn_Battle_CommonBigList { get; private set; }

		public UIEventP0 u_EventHelp { get; private set; }

		protected UIEventHandleP0 u_EventHelpHandle { get; private set; }

		public UIEventP0 u_EventPreview { get; private set; }

		protected UIEventHandleP0 u_EventPreviewHandle { get; private set; }

		public UIEventP0 u_EventGiveUp { get; private set; }

		protected UIEventHandleP0 u_EventGiveUpHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_BoxProgress);
			lstRes.Add(Item_BoxSettlement);
			lstRes.Add(Item_CommonItem_Num);
		}

		protected sealed override void UIBind()
		{
			((PVPTreasureChestPanelBase)(this)).u_ComPVPTreasureChestPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPVPTreasureChestPanelUIAnimationAdapter")));
			((PVPTreasureChestPanelBase)(this)).u_ComTicketState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTicketState")));
			((PVPTreasureChestPanelBase)(this)).u_ComBtn_PreviewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_PreviewRectTransform")));
			((PVPTreasureChestPanelBase)(this)).u_ComTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitleRectTransform")));
			((PVPTreasureChestPanelBase)(this)).u_ComBtn_helpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_helpRectTransform")));
			((PVPTreasureChestPanelBase)(this)).u_ComProgressRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComProgressRectTransform")));
			((PVPTreasureChestPanelBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((PVPTreasureChestPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((PVPTreasureChestPanelBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((PVPTreasureChestPanelBase)(this)).u_ComVX_RingRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComVX_RingRawImage")));
			((PVPTreasureChestPanelBase)(this)).u_ComVX_RenderSpaceTransform = (Transform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Transform>((string)("u_ComVX_RenderSpaceTransform")));
			((PVPTreasureChestPanelBase)(this)).u_ComVX_ShowCameraCamera = (Camera)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Camera>((string)("u_ComVX_ShowCameraCamera")));
			((PVPTreasureChestPanelBase)(this)).u_ComVX_RingFrontImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComVX_RingFrontImage")));
			((PVPTreasureChestPanelBase)(this)).u_ComUI_VX_Ring_EffectAnimation = (UnityEngine.Animation)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.Animation>((string)("u_ComUI_VX_Ring_EffectAnimation")));
			((PVPTreasureChestPanelBase)(this)).u_EventHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHelp")));
			((PVPTreasureChestPanelBase)(this)).u_EventHelpHandle = (UIEventHandleP0)(((UIEventP0)(((PVPTreasureChestPanelBase)(this)).u_EventHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHelpAction))));
			((PVPTreasureChestPanelBase)(this)).u_EventPreview = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPreview")));
			((PVPTreasureChestPanelBase)(this)).u_EventPreviewHandle = (UIEventHandleP0)(((UIEventP0)(((PVPTreasureChestPanelBase)(this)).u_EventPreview)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPreviewAction))));
			((PVPTreasureChestPanelBase)(this)).u_EventGiveUp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventGiveUp")));
			((PVPTreasureChestPanelBase)(this)).u_EventGiveUpHandle = (UIEventHandleP0)(((UIEventP0)(((PVPTreasureChestPanelBase)(this)).u_EventGiveUp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventGiveUpAction))));
			((PVPTreasureChestPanelBase)(this)).u_UIBtn_Battle_Back = (Btn_Battle_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Back>((string)("Btn_Battle_Back")));
			((PVPTreasureChestPanelBase)(this)).u_UIBtn_Core = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_Core")));
			((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_Confirm")));
			((PVPTreasureChestPanelBase)(this)).Btn_Battle_CommonBigList = (List<Btn_Battle_CommonBig>)(new List<Btn_Battle_CommonBig>(2)
			{
				((PVPTreasureChestPanelBase)(this)).u_UIBtn_Core,
				((PVPTreasureChestPanelBase)(this)).u_UIBtn_Confirm
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PVPTreasureChestPanelBase)(this)).u_EventHelp)).Remove((UIEventHandleP0)(((PVPTreasureChestPanelBase)(this)).u_EventHelpHandle));
			((UIEventP0)(((PVPTreasureChestPanelBase)(this)).u_EventPreview)).Remove((UIEventHandleP0)(((PVPTreasureChestPanelBase)(this)).u_EventPreviewHandle));
			((UIEventP0)(((PVPTreasureChestPanelBase)(this)).u_EventGiveUp)).Remove((UIEventHandleP0)(((PVPTreasureChestPanelBase)(this)).u_EventGiveUpHandle));
		}

		protected virtual void OnEventHelpAction()
		{
		}

		protected virtual void OnEventPreviewAction()
		{
		}

		protected virtual void OnEventGiveUpAction()
		{
		}

		public virtual void ApplyStateTicketState(ETicketState stateEnum)
		{
			((UIStateBinder)(((PVPTreasureChestPanelBase)(this)).u_ComTicketState)).ApplyState(((int)stateEnum));
		}
	}
}
