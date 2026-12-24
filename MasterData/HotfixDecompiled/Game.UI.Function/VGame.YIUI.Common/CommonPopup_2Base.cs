namespace VGame.YIUI.Common
{
	public abstract class CommonPopup_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "CommonPopup_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/CommonPopup_2.prefab";

		public UIButton u_ComPoint_1Button { get; private set; }

		public UIButton u_ComPoint_2Button { get; private set; }

		public UIButton u_ComWhiteMaskButton { get; private set; }

		public UIButton u_ComBgButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Animator u_ComCommonPopup_2Animator { get; private set; }

		public UIEventP0 u_EventClosePanel { get; private set; }

		protected UIEventHandleP0 u_EventClosePanelHandle { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CommonPopup_2Base)(this)).u_ComPoint_1Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPoint_1Button")));
			((CommonPopup_2Base)(this)).u_ComPoint_2Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPoint_2Button")));
			((CommonPopup_2Base)(this)).u_ComWhiteMaskButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComWhiteMaskButton")));
			((CommonPopup_2Base)(this)).u_ComBgButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBgButton")));
			((CommonPopup_2Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CommonPopup_2Base)(this)).u_ComCommonPopup_2Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCommonPopup_2Animator")));
			((CommonPopup_2Base)(this)).u_EventClosePanel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClosePanel")));
			((CommonPopup_2Base)(this)).u_EventClosePanelHandle = (UIEventHandleP0)(((UIEventP0)(((CommonPopup_2Base)(this)).u_EventClosePanel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClosePanelAction))));
			((CommonPopup_2Base)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CommonPopup_2Base)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CommonPopup_2Base)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonPopup_2Base)(this)).u_EventClosePanel)).Remove((UIEventHandleP0)(((CommonPopup_2Base)(this)).u_EventClosePanelHandle));
			((UIEventP0)(((CommonPopup_2Base)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CommonPopup_2Base)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventClosePanelAction()
		{
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
