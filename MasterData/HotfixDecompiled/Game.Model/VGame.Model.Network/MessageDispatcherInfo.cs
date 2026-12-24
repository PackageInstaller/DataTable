namespace VGame.Model.Network
{
	public class MessageDispatcherInfo
	{
		public SceneType SceneType { get; }

		public IMHandler IMHandler { get; }

		public MessageDispatcherInfo(SceneType sceneType, IMHandler imHandler)
		{
			SceneType = sceneType;
			IMHandler = imHandler;
		}
	}
}
