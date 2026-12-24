namespace GCloud.Dolphin
{
	public class DolphinInfoStringEnglish : IDolphinInfoStringInterface
	{
		public string strUpdateInfoDefault = "Updating.";

		public string strUpdateInfoGettingAppVersion = "Getting Version Info";

		public string strUpdateInfoGettingSrcVersion = "Getting Version Info";

		public string strUpdateInfoFirstExtract = "Unpacking Game Resources";

		public string strUpdateInfoApkDownloadConfig = "Downloading Configuration File";

		public string strUpdateInfoApkDownDiff = "Downloading Files";

		public string strUpdateInfoApkDownFull = "Downloading Files";

		public string strUpdateInfoApkCheckCompleted = "Checking Files";

		public string strUpdateInfoApkCheckLocal = "Checking Files";

		public string strUpdateInfoApkCheckConfig = "Checking Files";

		public string strUpdateInfoApkCheckDiff = "Checking Files";

		public string strUpdateInfoApkMergeDiff = "Merging Files";

		public string strUpdateInfoApkCheckFull = "Checking Files";

		public string strUpdateInfoApkCheckPredownload = "Checking PreDownload Files";

		public string strUpdateInfoSourceDownloadList = "Downloading Configuration File";

		public string strUpdateInfoSourcePrepareUpdate = "Preparing to Update";

		public string strUpdateInfoSourceAnalyseDiff = "Analyzing Files";

		public string strUpdateInfoSourceDownload = "Downloading Resources";

		public string strUpdateInfoSourceExtract = "Unpacking Game Resources";

		public string strUpdateInfoSourceCheckPredownload = "Checking PreDownload Resource Files";

		public string strUpdateInfoSourceExtractPredownload = "Unpacking Predownload Resources Files";

		public string GetUpdateInfoString(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, UpdateType updatetype, ref bool isDownloading)
		{
			isDownloading = false;
			switch (curVersionStage)
			{
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_Dolphin_Version:
				if (updatetype == UpdateType.UpdateType_Source)
				{
					return strUpdateInfoGettingSrcVersion;
				}
				return strUpdateInfoGettingAppVersion;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_FirstExtract:
				return strUpdateInfoFirstExtract;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateDownConfig:
				isDownloading = true;
				return strUpdateInfoApkDownloadConfig;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateDownDiffFile:
				isDownloading = true;
				return strUpdateInfoApkDownDiff;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateDownFullApk:
				isDownloading = true;
				return strUpdateInfoApkDownFull;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateCheckCompletedApk:
				return strUpdateInfoApkCheckCompleted;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateCheckLocalApk:
				return strUpdateInfoApkCheckLocal;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateCheckConfig:
				return strUpdateInfoApkCheckConfig;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateCheckDiff:
				return strUpdateInfoApkCheckDiff;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateCheckFull:
				return strUpdateInfoApkCheckFull;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceUpdateDownloadList:
				isDownloading = true;
				return strUpdateInfoSourceDownloadList;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourcePrepareUpdate:
				return strUpdateInfoSourcePrepareUpdate;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceAnalyseDiff:
				return strUpdateInfoSourceAnalyseDiff;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceDownload:
				isDownloading = true;
				return strUpdateInfoSourceDownload;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceExtract:
				return strUpdateInfoSourceExtract;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateCheckPredownloadApk:
				return strUpdateInfoApkCheckPredownload;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceCheckPredownloadPatch:
				return strUpdateInfoSourceCheckPredownload;
			case IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceExtractPredownloadPatch:
				return strUpdateInfoSourceExtractPredownload;
			default:
				return strUpdateInfoDefault;
			}
		}
	}
}
