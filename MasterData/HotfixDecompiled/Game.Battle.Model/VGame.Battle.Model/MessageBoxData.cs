namespace VGame.Battle.Model
{
	public class MessageBoxData
	{
		public MessageBoxStyle style;

		public MessageBoxType type;

		public string title;

		public string subtitle;

		public string content;

		public string okLabel;

		public string cancelLabel;

		public object[] args;

		public Action<MessageBoxCallbackData> callback;

		public bool enableUIBlur = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public BtnColor cancelButtonColor;

		public BtnColor okButtonColor = (BtnColor)(1);

		public System.Action onDismiss;
	}
}
