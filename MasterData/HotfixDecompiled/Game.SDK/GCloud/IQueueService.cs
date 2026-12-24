namespace GCloud
{
	public interface IQueueService
	{
		event QueueStatusHandler QueueStatusEvent;

		event QueueFinishedHandler QueueFinishedEvent;

		bool Initialize(QueueInitInfo initInfo);

		bool JoinQueue(string zoneId, string queflag);

		bool ExitQueue();

		void Update();

		bool IsServiceEnabled();
	}
}
