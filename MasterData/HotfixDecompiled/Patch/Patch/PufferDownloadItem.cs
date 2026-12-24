namespace Patch
{
	[Serializable]
	public class PufferDownloadItem
	{
		public ulong PufferFileId;

		public string GamePath;

		public string Category;

		public ulong FileSize;

		public string Md5;

		public DownloadItemState State;

		public int Priority = 50;

		public string Tag;

		public ulong DownloadedSize;

		public float Progress;

		public uint ErrorCode;

		public string ErrorMsg;

		public int RetryCount;

		public DateTime NextRetryTime;

		public ulong PufferTaskId = ulong.MaxValue;

		public DateTime CreateTime;

		public DateTime StartTime;

		public DateTime EndTime;

		public bool IsTerminated
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(43))
				{
					return WrappersManagerImpl.GetPatch(43).__Gen_Wrap_14(this);
				}
				if (State != DownloadItemState.Completed && State != DownloadItemState.Failed)
				{
					return State == DownloadItemState.Cancelled;
				}
				return true;
			}
		}

		public bool IsActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(710))
				{
					return WrappersManagerImpl.GetPatch(710).__Gen_Wrap_14(this);
				}
				if (State != DownloadItemState.Pending)
				{
					return State == DownloadItemState.Downloading;
				}
				return true;
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(711))
			{
				return WrappersManagerImpl.GetPatch(711).__Gen_Wrap_8(this);
			}
			return string.Format("[{0}] {1} state={2} progress={3:P1} priority={4} taskId={5}", Category, GamePath, State, Progress, Priority, (PufferTaskId == ulong.MaxValue) ? "N/A" : PufferTaskId.ToString());
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
