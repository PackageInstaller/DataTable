namespace VGame.Model.Network
{
	public class MessageQueue
	{
		public List<UnroutedMessage> _messages = new List<UnroutedMessage>();

		public int _msgSize;

		public int _msgIndex;

		public MessageRouter _msgRouter;

		public MessageQueue(MessageRouter router)
		{
			_msgRouter = router;
		}
	}
}
