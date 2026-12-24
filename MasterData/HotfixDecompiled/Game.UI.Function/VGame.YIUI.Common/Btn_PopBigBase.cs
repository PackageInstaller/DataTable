namespace VGame.YIUI.Common
{
	public abstract class Btn_PopBigBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Btn_PopBig";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_PopBig.prefab";

		public UIButton u_ComBtn_PopBigButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConfirmTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventConfirm { get; private set; }

		protected UIEventHandleP0 u_EventConfirmHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_PopBigBase)(this)).u_ComBtn_PopBigButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PopBigButton")));
			((Btn_PopBigBase)(this)).u_ComTxt_ConfirmTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConfirmTextMeshProUGUI")));
			((Btn_PopBigBase)(this)).u_EventConfirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventConfirm")));
			((Btn_PopBigBase)(this)).u_EventConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_PopBigBase)(this)).u_EventConfirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventConfirmAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_PopBigBase)(this)).u_EventConfirm)).Remove((UIEventHandleP0)(((Btn_PopBigBase)(this)).u_EventConfirmHandle));
		}

		protected virtual void OnEventConfirmAction()
		{
		}
	}
}
