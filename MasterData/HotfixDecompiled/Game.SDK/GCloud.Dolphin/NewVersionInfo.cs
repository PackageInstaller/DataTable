namespace GCloud.Dolphin
{
	public struct NewVersionInfo
	{
		public string versionStr;

		public ulong needDownloadSize;

		public ulong totalDownloadSize;

		public ulong fullApkSize;

		public bool isForce;

		public bool isApkDiffUpdating;

		public UpdateType updateType;

		public string userDefineStr;

		public bool isCurrentNewest;

		public bool isAuditVersion;

		public bool isGrayVersion;

		public bool isNormalVersion;

		public bool canGrayUpdate;

		public bool canPreUpdate;

		public string fileInfoStr;
	}
}
