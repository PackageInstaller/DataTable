namespace VGame.YIUI.MapLoading
{
	public abstract class MapLoadingPanelBase : BasePanel
	{
		public const string PkgName = "MapLoading";

		public const string ResName = "MapLoadingPanel";

		public const string ResLoadPath = "VGameUI/MapLoading/Prefabs/MapLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(1);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public TextMeshProUGUI u_ComW_ProgressTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComW_SliderSlider { get; private set; }

		public RectTransform u_ComPanelBgRectTransform { get; private set; }

		public UIButton u_ComBtnNoticeButton { get; private set; }

		public UIButton u_ComLeftButtonUIButton { get; private set; }

		public UIButton u_ComMiddleButtonUIButton { get; private set; }

		public UIButton u_ComRightButtonUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxtProgressTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtGameVerTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTipTextTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventOpenNotice { get; private set; }

		protected UIEventHandleP0 u_EventOpenNoticeHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MapLoadingPanelBase)(this)).u_ComW_ProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_ProgressTextMeshProUGUI")));
			((MapLoadingPanelBase)(this)).u_ComW_SliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComW_SliderSlider")));
			((MapLoadingPanelBase)(this)).u_ComPanelBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanelBgRectTransform")));
			((MapLoadingPanelBase)(this)).u_ComBtnNoticeButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnNoticeButton")));
			((MapLoadingPanelBase)(this)).u_ComLeftButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComLeftButtonUIButton")));
			((MapLoadingPanelBase)(this)).u_ComMiddleButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMiddleButtonUIButton")));
			((MapLoadingPanelBase)(this)).u_ComRightButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComRightButtonUIButton")));
			((MapLoadingPanelBase)(this)).u_ComTxtProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtProgressTextMeshProUGUI")));
			((MapLoadingPanelBase)(this)).u_ComTxtGameVerTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtGameVerTextMeshProUGUI")));
			((MapLoadingPanelBase)(this)).u_ComTipTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipTextTextMeshProUGUI")));
			((MapLoadingPanelBase)(this)).u_EventOpenNotice = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenNotice")));
			((MapLoadingPanelBase)(this)).u_EventOpenNoticeHandle = (UIEventHandleP0)(((UIEventP0)(((MapLoadingPanelBase)(this)).u_EventOpenNotice)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenNoticeAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MapLoadingPanelBase)(this)).u_EventOpenNotice)).Remove((UIEventHandleP0)(((MapLoadingPanelBase)(this)).u_EventOpenNoticeHandle));
		}

		protected virtual void OnEventOpenNoticeAction()
		{
		}
	}
}
