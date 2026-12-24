namespace GCloud
{
	public class QueueService : ApolloObject, IQueueService
	{
		private static IQueueService instance;

		public static IQueueService Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new QueueService();
				}
				return instance;
			}
		}

		public event QueueStatusHandler QueueStatusEvent;

		public event QueueFinishedHandler QueueFinishedEvent;

		public bool Initialize(QueueInitInfo initInfo)
		{
			if (initInfo != null)
			{
				if (!initInfo.Encode(out var buffer))
				{
					return false;
				}
				return gcloud_queue_initialize(buffer, buffer.Length);
			}
			return false;
		}

		public bool JoinQueue(string zoneId, string queflag)
		{
			return gcloud_queue_join(zoneId, queflag);
		}

		public bool ExitQueue()
		{
			return gcloud_queue_exit();
		}

		public new void Update()
		{
			gcloud_queue_update();
		}

		public bool IsServiceEnabled()
		{
			return gcloud_queue_is_service_enabled();
		}

		private void OnQueueStatusProc(int error, byte[] data)
		{
			Result result = new Result();
			result.ErrorCode = (ErrorCode)error;
			QueueStatusInfo queueStatusInfo = new QueueStatusInfo();
			queueStatusInfo.Decode(data);
			if (QueueStatusEvent != null)
			{
				QueueStatusEvent(result, queueStatusInfo);
			}
		}

		private void OnQueueFinishedProc(int error, byte[] data)
		{
			Result result = new Result();
			result.ErrorCode = (ErrorCode)error;
			QueueFinishedInfo queueFinishedInfo = new QueueFinishedInfo();
			queueFinishedInfo.Decode(data);
			if (QueueFinishedEvent != null)
			{
				QueueFinishedEvent(result, queueFinishedInfo);
			}
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_queue_initialize(byte[] data, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_queue_join([MarshalAs(UnmanagedType.LPStr)] string zondId, [MarshalAs(UnmanagedType.LPStr)] string queflag);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_queue_exit();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_queue_update();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_queue_is_service_enabled();
	}
}
