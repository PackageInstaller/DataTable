namespace VGame.YIUI.PopupDialog
{
	public class PopupDialogPanelData
	{
		public string content;

		public PopupDialogPanelStyle style;

		public string okLabel = "确认";

		public string cancelLabel = "取消";

		public bool OpenReminderAgain = (byte)(1) != 0;

		public bool IsReminderAgain;

		public Action<PopupDialogPanelCallbackData> callback;
	}
}
