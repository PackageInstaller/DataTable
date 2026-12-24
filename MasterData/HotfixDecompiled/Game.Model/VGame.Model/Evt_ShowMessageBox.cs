namespace VGame.Model
{
	public struct Evt_ShowMessageBox
	{
		public string content;

		public Action<MessageBoxCallbackData> callback;

		public MessageBoxStyle style;

		public MessageBoxType type;

		public string okLabel;

		public string cancelLabel;
	}
}
