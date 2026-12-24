namespace VGame.YIUI.Phone
{
	public abstract class ScanViewBase : BaseView
	{
		public enum EScan
		{
			Default,
			UnRecognized,
			CanRecognize,
			Recognizing
		}

		public enum EProcess
		{
			Star,
			Scan,
			ShowPhoto
		}

		public enum EGuidanceArrow
		{
			Hide,
			Show
		}

		public enum EScanBtn
		{
			Default,
			Identifying
		}

		public enum EPictureType
		{
			ShowHorizontalPicture,
			ShowVerticalPicture
		}

		public const string PkgName = "Phone";

		public const string ResName = "ScanView";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/ScanView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComScan { get; private set; }

		public UIAnimationAdapter u_ComScanViewUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComProcess { get; private set; }

		public UIStateBinder u_ComGuidanceArrow { get; private set; }

		public RectTransform u_ComScanViewPanelRectTransform { get; private set; }

		public RawImage u_ComRenderimgRawImage { get; private set; }

		public DragCallback u_ComDragBtnDragCallback { get; private set; }

		public RectTransform u_ComScanBtnImage { get; private set; }

		public UIStateBinder u_ComScanBtn { get; private set; }

		public Image u_ComSlider_ProgressImage { get; private set; }

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComAlbumTargetRectTransform { get; private set; }

		public UIStateBinder u_ComPictureType { get; private set; }

		public Image u_ComHorizontalPhotoImage { get; private set; }

		public Image u_ComVerticalPhotoImage { get; private set; }

		public UIButton u_ComPhotoCloseUIButton { get; private set; }

		public RectTransform u_ComPanel_StartRectTransform { get; private set; }

		public RectTransform u_ComNode_GudianceRectTransform { get; private set; }

		public UIEventP0 u_EventEvt_PhotoShowClose { get; private set; }

		protected UIEventHandleP0 u_EventEvt_PhotoShowCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ScanViewBase)(this)).u_ComScan = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComScan")));
			((ScanViewBase)(this)).u_ComScanViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComScanViewUIAnimationAdapter")));
			((ScanViewBase)(this)).u_ComProcess = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComProcess")));
			((ScanViewBase)(this)).u_ComGuidanceArrow = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGuidanceArrow")));
			((ScanViewBase)(this)).u_ComScanViewPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComScanViewPanelRectTransform")));
			((ScanViewBase)(this)).u_ComRenderimgRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComRenderimgRawImage")));
			((ScanViewBase)(this)).u_ComDragBtnDragCallback = (DragCallback)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragCallback>((string)("u_ComDragBtnDragCallback")));
			((ScanViewBase)(this)).u_ComScanBtnImage = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComScanBtnImage")));
			((ScanViewBase)(this)).u_ComScanBtn = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComScanBtn")));
			((ScanViewBase)(this)).u_ComSlider_ProgressImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComSlider_ProgressImage")));
			((ScanViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_FriendNameTextMeshProUGUI")));
			((ScanViewBase)(this)).u_ComAlbumTargetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAlbumTargetRectTransform")));
			((ScanViewBase)(this)).u_ComPictureType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPictureType")));
			((ScanViewBase)(this)).u_ComHorizontalPhotoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHorizontalPhotoImage")));
			((ScanViewBase)(this)).u_ComVerticalPhotoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComVerticalPhotoImage")));
			((ScanViewBase)(this)).u_ComPhotoCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPhotoCloseUIButton")));
			((ScanViewBase)(this)).u_ComPanel_StartRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_StartRectTransform")));
			((ScanViewBase)(this)).u_ComNode_GudianceRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_GudianceRectTransform")));
			((ScanViewBase)(this)).u_EventEvt_PhotoShowClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventEvt_PhotoShowClose")));
			((ScanViewBase)(this)).u_EventEvt_PhotoShowCloseHandle = (UIEventHandleP0)(((UIEventP0)(((ScanViewBase)(this)).u_EventEvt_PhotoShowClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventEvt_PhotoShowCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ScanViewBase)(this)).u_EventEvt_PhotoShowClose)).Remove((UIEventHandleP0)(((ScanViewBase)(this)).u_EventEvt_PhotoShowCloseHandle));
		}

		protected virtual void OnEventEvt_PhotoShowCloseAction()
		{
		}

		public virtual void ApplyStateScan(EScan stateEnum)
		{
			((UIStateBinder)(((ScanViewBase)(this)).u_ComScan)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateProcess(EProcess stateEnum)
		{
			((UIStateBinder)(((ScanViewBase)(this)).u_ComProcess)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateGuidanceArrow(EGuidanceArrow stateEnum)
		{
			((UIStateBinder)(((ScanViewBase)(this)).u_ComGuidanceArrow)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateScanBtn(EScanBtn stateEnum)
		{
			((UIStateBinder)(((ScanViewBase)(this)).u_ComScanBtn)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatePictureType(EPictureType stateEnum)
		{
			((UIStateBinder)(((ScanViewBase)(this)).u_ComPictureType)).ApplyState(((int)stateEnum));
		}
	}
}
