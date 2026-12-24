namespace GCloud.Dolphin
{
	internal class DolphinInfoString : IDolphinInfoStringInterface
	{
		public string strUpdateInfoDefault = "正在更新中";

		public string strUpdateInfoGettingAppVersion = "获取程序版本信息";

		public string strUpdateInfoGettingSrcVersion = "获取资源版本信息";

		public string strUpdateInfoFirstExtract = "释放资源";

		public string strUpdateInfoApkDownloadConfig = "下载配置文件";

		public string strUpdateInfoApkDownDiff = "下载差异文件";

		public string strUpdateInfoApkDownFull = "下载文件";

		public string strUpdateInfoApkCheckCompleted = "校验文件";

		public string strUpdateInfoApkCheckLocal = "校验文件";

		public string strUpdateInfoApkCheckConfig = "校验文件";

		public string strUpdateInfoApkCheckDiff = "校验文件";

		public string strUpdateInfoApkMergeDiff = "合并差异文件";

		public string strUpdateInfoApkCheckFull = "校验文件";

		public string strUpdateInfoApkCheckPredownload = "校验预下载文件";

		public string strUpdateInfoSourceDownloadList = "下载配置文件";

		public string strUpdateInfoSourcePrepareUpdate = "准备更新";

		public string strUpdateInfoSourceAnalyseDiff = "分析差异";

		public string strUpdateInfoSourceDownload = "下载资源";

		public string strUpdateInfoSourceExtract = "解压资源";

		public string strUpdateInfoSourceCheckPredownload = "校验预下载资源文件";

		public string strUpdateInfoSourceExtractPredownload = "解压预下载资源文件";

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
