namespace VGame.YIUI.LongSubtitles
{
	public abstract class LongSubtitlesPanelBase : BasePanel
	{
		public enum Ethreemodelswitching
		{
			PictureModel,
			WhiteModel,
			BlackModel
		}

		public const string PkgName = "LongSubtitles";

		public const string ResName = "LongSubtitlesPanel";

		public const string ResLoadPath = "VGameUI/LongSubtitles/Prefabs/LongSubtitlesPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 60;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComUI_LongSuntitleRectTransform { get; private set; }

		public UIStateBinder u_ComThreemodelswitching { get; private set; }

		public CanvasGroup u_ComPanel_WhiteModelCanvasGroup { get; private set; }

		public CanvasGroup u_ComPanel_BlackModelCanvasGroup { get; private set; }

		public CanvasGroup u_ComImgBgCanvasGroup { get; private set; }

		public Image u_ComImgBgImage { get; private set; }

		public AspectRatioFitter u_ComImg_PicAspectRatioFitter { get; private set; }

		public TextMeshProUGUI u_ComSubTitleTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComSubTitleCanvasGroup { get; private set; }

		public TypeWriter u_ComSubTitleTypeWriter { get; private set; }

		public CanvasGroup u_ComButtonCanvasGroup { get; private set; }

		public UIButton u_ComButtonButton { get; private set; }

		public UIButton u_ComBtn_AutoUIButton { get; private set; }

		public UIButton u_ComBtn_RateUIButton { get; private set; }

		public UIButton u_ComBtn_ParintUIButton { get; private set; }

		public UIEventP0 u_EventPlayFinished { get; private set; }

		protected UIEventHandleP0 u_EventPlayFinishedHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((LongSubtitlesPanelBase)(this)).u_ComUI_LongSuntitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_LongSuntitleRectTransform")));
			((LongSubtitlesPanelBase)(this)).u_ComThreemodelswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComThreemodelswitching")));
			((LongSubtitlesPanelBase)(this)).u_ComPanel_WhiteModelCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComPanel_WhiteModelCanvasGroup")));
			((LongSubtitlesPanelBase)(this)).u_ComPanel_BlackModelCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComPanel_BlackModelCanvasGroup")));
			((LongSubtitlesPanelBase)(this)).u_ComImgBgCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComImgBgCanvasGroup")));
			((LongSubtitlesPanelBase)(this)).u_ComImgBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgBgImage")));
			((LongSubtitlesPanelBase)(this)).u_ComImg_PicAspectRatioFitter = (AspectRatioFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<AspectRatioFitter>((string)("u_ComImg_PicAspectRatioFitter")));
			((LongSubtitlesPanelBase)(this)).u_ComSubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSubTitleTextMeshProUGUI")));
			((LongSubtitlesPanelBase)(this)).u_ComSubTitleCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComSubTitleCanvasGroup")));
			((LongSubtitlesPanelBase)(this)).u_ComSubTitleTypeWriter = (TypeWriter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TypeWriter>((string)("u_ComSubTitleTypeWriter")));
			((LongSubtitlesPanelBase)(this)).u_ComButtonCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComButtonCanvasGroup")));
			((LongSubtitlesPanelBase)(this)).u_ComButtonButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonButton")));
			((LongSubtitlesPanelBase)(this)).u_ComBtn_AutoUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AutoUIButton")));
			((LongSubtitlesPanelBase)(this)).u_ComBtn_RateUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_RateUIButton")));
			((LongSubtitlesPanelBase)(this)).u_ComBtn_ParintUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ParintUIButton")));
			((LongSubtitlesPanelBase)(this)).u_EventPlayFinished = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPlayFinished")));
			((LongSubtitlesPanelBase)(this)).u_EventPlayFinishedHandle = (UIEventHandleP0)(((UIEventP0)(((LongSubtitlesPanelBase)(this)).u_EventPlayFinished)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPlayFinishedAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((LongSubtitlesPanelBase)(this)).u_EventPlayFinished)).Remove((UIEventHandleP0)(((LongSubtitlesPanelBase)(this)).u_EventPlayFinishedHandle));
		}

		protected virtual void OnEventPlayFinishedAction()
		{
		}

		public virtual void ApplyStatethreemodelswitching(Ethreemodelswitching stateEnum)
		{
			((UIStateBinder)(((LongSubtitlesPanelBase)(this)).u_ComThreemodelswitching)).ApplyState(((int)stateEnum));
		}
	}
}
