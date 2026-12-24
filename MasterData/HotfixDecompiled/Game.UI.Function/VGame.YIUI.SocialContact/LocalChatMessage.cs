namespace VGame.YIUI.SocialContact
{
	[Serializable]
	public class LocalChatMessage
	{
		public string Content;

		public long SendTime;

		public ulong SenderId;

		public string SenderName;

		public ulong ReceiverId;

		public string ReceiverName;
	}
}
