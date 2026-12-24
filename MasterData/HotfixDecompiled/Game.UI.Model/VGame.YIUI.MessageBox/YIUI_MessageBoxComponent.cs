namespace VGame.YIUI.MessageBox
{
	public class YIUI_MessageBoxComponent : Entity, IAwake, IDestroy
	{
		public const string defaultOKLabel = "确 认";

		public const string defaultCancelLabel = "取 消";

		public static readonly List<MessageBoxData> datas = new List<MessageBoxData>();

		public object[] args;

		public MessageBoxData Data { get; set; }

		public Action<MessageBoxCallbackData> OnCloseCallback { get; set; }
	}
}
