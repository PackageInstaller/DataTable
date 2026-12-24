namespace VGame.Model
{
	public class OssLogQueueData
	{
		public Queue<OssLogRequest> RequestQueue = new Queue<OssLogRequest>();

		public bool IsProcessing;

		public long LastSendTime;
	}
}
