namespace VGame.YIUI.PlotRecapPopup
{
	public abstract class PlotRecapPopupPanelBase : BasePanel
	{
		public const string PkgName = "PlotRecapPopup";

		public const string ResName = "PlotRecapPopupPanel";

		public const string ResLoadPath = "VGameUI/PlotRecapPopup/Prefabs/PlotRecapPopupPanel.prefab";

		public static string PlotInfoSummaryItem = "VGameUI/PlotRecapPopup/Prefabs/DependentRes/PlotInfoSummaryItem.prefab";

		public static string PlotTreePopUpPictureItem = "VGameUI/PlotRecapPopup/Prefabs/DependentRes/PlotTreePopUpPictureItem.prefab";

		public static string Btn_Common_MidPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_1YIUIPrefabSlot { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_1 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_2 { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		public UIEventP0 u_EventOnclickClose { get; private set; }

		protected UIEventHandleP0 u_EventOnclickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(PlotInfoSummaryItem);
			lstRes.Add(PlotTreePopUpPictureItem);
			lstRes.Add(Btn_Common_MidPath);
		}

		protected sealed override void UIBind()
		{
			((PlotRecapPopupPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PlotRecapPopupPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((PlotRecapPopupPanelBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_2YIUIPrefabSlot")));
			((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_1YIUIPrefabSlot")));
			((PlotRecapPopupPanelBase)(this)).u_EventOnclickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnclickClose")));
			((PlotRecapPopupPanelBase)(this)).u_EventOnclickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((PlotRecapPopupPanelBase)(this)).u_EventOnclickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnclickCloseAction))));
			((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_1"), (UIBase)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1));
			((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rumTimeChildUIBase = ((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1;
			((UIBase)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetState((StateBindTreeNode)(((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.StateBindTreeNode));
			((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_2"), (UIBase)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2));
			((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rumTimeChildUIBase = ((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2;
			((UIBase)(((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetState((StateBindTreeNode)(((PlotRecapPopupPanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.StateBindTreeNode));
			((PlotRecapPopupPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_1,
				((PlotRecapPopupPanelBase)(this)).u_UIBtn_Common_Mid_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PlotRecapPopupPanelBase)(this)).u_EventOnclickClose)).Remove((UIEventHandleP0)(((PlotRecapPopupPanelBase)(this)).u_EventOnclickCloseHandle));
		}

		protected virtual void OnEventOnclickCloseAction()
		{
		}
	}
}
