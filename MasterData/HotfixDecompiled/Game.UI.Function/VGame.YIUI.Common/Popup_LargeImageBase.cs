namespace VGame.YIUI.Common
{
	public abstract class Popup_LargeImageBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Popup_LargeImage";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/PopUp/Popup_LargeImage.prefab";

		public Animator u_ComPopup_LargeImageAnimator { get; private set; }

		public Image u_ComImg_IllustrationImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Popup_LargeImageBase)(this)).u_ComPopup_LargeImageAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPopup_LargeImageAnimator")));
			((Popup_LargeImageBase)(this)).u_ComImg_IllustrationImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IllustrationImage")));
			((Popup_LargeImageBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((Popup_LargeImageBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Popup_LargeImageBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Popup_LargeImageBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Popup_LargeImageBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Popup_LargeImageBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
