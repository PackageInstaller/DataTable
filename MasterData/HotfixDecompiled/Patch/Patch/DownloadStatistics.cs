namespace Patch
{
	public struct DownloadStatistics
	{
		public int Total;

		public int Pending;

		public int Downloading;

		public int Paused;

		public int Completed;

		public int Failed;

		public int Cancelled;

		public ulong TotalSize;

		public ulong DownloadedSize;

		public float OverallProgress
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(548))
				{
					return WrappersManagerImpl.GetPatch(548).__Gen_Wrap_119(ref this);
				}
				if (TotalSize == 0)
				{
					return 0f;
				}
				return (float)DownloadedSize / (float)TotalSize;
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(762))
			{
				return WrappersManagerImpl.GetPatch(762).__Gen_Wrap_161(ref this);
			}
			return $"Total={Total} Pending={Pending} Downloading={Downloading} Paused={Paused} Completed={Completed} Failed={Failed} Cancelled={Cancelled} Progress={OverallProgress:P1} ({DownloadedSize}/{TotalSize} bytes)";
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
