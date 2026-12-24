namespace GCloud
{
	public class QueueServiceFactory
	{
		public static IQueueService CreateInstance()
		{
			return QueueService.Instance;
		}
	}
}
