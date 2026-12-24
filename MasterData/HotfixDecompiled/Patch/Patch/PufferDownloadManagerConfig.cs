namespace Patch
{
	public class PufferDownloadManagerConfig
	{
		public string PufferServerUrl;

		public uint PufferProductId;

		public long PufferGameId;

		public string ResDir = "ResPuffer/";

		public string EifsDir = "puffer_eifs/";

		public uint MaxDownloadSpeed;

		public uint MaxDownTask = 3u;

		public uint MaxDownloadsPerTask = 3u;

		public bool NeedCheck = true;

		public bool NeedFileRestore = true;

		public bool RemoveOldWhenUpdate = true;

		public int MaxRetryCount = 3;

		public PufferVersionType VersionType;

		public PufferUpdateInitType PufferUpdateType;

		public uint DolphinProductId;

		public string DolphinAppVersion = "";

		public string DolphinResVersion = "";

		public bool EnableIOSBGDownload;

		public ShowCurrentFileListType ShowFileList;

		public int ConnectorType = 2;
	}
}
