namespace GCloud.Dolphin
{
	public class UpdateInitInfo
	{
		public UpdateInitType updateInitType = UpdateInitType.UpdateInitType_Normal;

		public string gameUpdateUrl;

		public string versionUrl;

		public uint updateChannelId;

		public string userId = "";

		public string worldId = "";

		public bool grayUpdate;

		public bool isCheckFileMd5;

		public bool getChannelConfig;

		public bool getRegionid;

		public bool bFirst_source_in_apk = true;

		public bool bObb_type = true;

		public string mNeedExtractList = "";

		public bool m_append_source_action = true;

		public bool mCreateDiffFilelist;

		public bool mEnableIOSBgDownload;

		public bool mEnableApkDiffUpdate = true;

		public string sdCardPath = "";

		public bool enableCDNGetVersion;

		public string cdnVersionUrl = "https://default.url.com";

		public VersionUpdateMode versionGetMode = VersionUpdateMode.UpdateVersionConnectNormal;

		public MergeFilelistType mergeFilelistType = MergeFilelistType.NormalNotMergeRes;

		public QtsUpdateInfo qtsUpdateInfo = new QtsUpdateInfo();

		public bool enableSNI;

		public bool bNoticeExtract;

		public bool isSkipVersionServer;

		public bool enableRemoveInvalidFilelist;

		public Dictionary<string, IntPtr> funDic = new Dictionary<string, IntPtr>();

		public Dictionary<string, uint> downloadConfigDic = new Dictionary<string, uint>();

		public DolphinImpType dolphinType;

		public uint maxDLTask = 6u;

		public uint maxDLPerTask = 3u;

		public uint minDLGapSize = 262144u;

		public uint maxConcurrentStreams = 1u;

		public int connectorType = 1;

		public uint dnsModeType = 1u;

		public DolphinDownloadEngineType dolphinDownloadEngineType = DolphinDownloadEngineType.NormalCurl;

		public ClientAuthInfo clientAuthInfo = new ClientAuthInfo();

		public DolphinSplitUpdateMode dolphinSplitUpdateMode;
	}
}
