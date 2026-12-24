namespace VGame.Battle.Model
{
	public class PopupDataBase
	{
		public CommonPopupState PopupState;

		public MessageBoxStyle Style = (MessageBoxStyle)7;

		public string OkLabel = "确认";

		public string OkLabelRight = "";

		public string CancelLabel = "取消";

		public string Title = "提示";

		public BtnPopupStyle ConfirmBtnStyle;

		public BtnPopupStyle CancelBtnStyle = (BtnPopupStyle)3;

		public bool CancelBtnInteractable = (byte)(1) != 0;

		public bool ConfirmBtnInteractable = (byte)(1) != 0;

		public int ConfirmBtnAudioId;
	}
}
