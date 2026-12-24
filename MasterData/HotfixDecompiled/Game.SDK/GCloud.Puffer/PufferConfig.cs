namespace GCloud.Puffer
{
	public class PufferConfig
	{
		public uint maxDownloadSpeed = 104857600u;

		public uint maxDownTask = 6u;

		public uint maxDownloadsPerTask = 3u;

		public string eifsDir;

		public string resDir;

		public string pufferServerUrl;

		public uint pufferProductId;

		public string pufferGroupMarkId = "";

		public bool needCheck;

		public bool needFileRestore;

		public bool removeOldWhenUpdate = true;

		public string userId = "";

		public long pufferGameId;

		public PufferUpdateInitType pufferUpdateType;

		public uint dolphinProductId;

		public string dolphinAppVersion = "";

		public string dolphinResVersion = "";

		public bool isAuditVersion;

		public bool enableIOSBGDownload;

		public Dictionary<string, IntPtr> funDic = new Dictionary<string, IntPtr>();

		public Dictionary<string, uint> downloadConfigDic = new Dictionary<string, uint>();

		public PufferImpType pufferType;

		public PufferVersionType versionType;

		public ShowCurrentFileListType showFileList;

		public bool enableSNI;

		public bool enableNewQtcVFSUpdatePackage;

		public uint maxConcurrentStreams = 1u;

		public bool enableExtractTempFile;

		public int connectorType = 1;

		public uint dnsModeType = 1u;

		public PufferDownloadEngineType pufferDownloadEngineType = PufferDownloadEngineType.NormalCurl;
	}
}
