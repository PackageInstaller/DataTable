namespace GCloud.Dolphin
{
	public interface DolphinCallBackInterface
	{
		void OnNoticeNewVersionInfo(NewVersionInfo newVersionInfo);

		void OnUpdateProgressInfo(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, string msg, ulong nowSize, ulong totalSize, bool isDownloading);

		void OnUpdateMessageBoxInfo(string msg, MessageBoxType msgBoxType, bool isError, uint errorCode);

		void OnNoticeInstallApk(string apkPath);

		void OnNoticeUpdateSuccess();

		void OnNoticeChangeSourceVersion(string newVersionStr);

		void OnNoticeFirstExtractSuccess();

		void OnNoticeServerCfgInfo(string config);

		byte OnNoticeSourceExtract();

		byte OnNoticeNextAction(IIPSMobileVersionCallBack.NOTICEACTIONTYPE type);

		void OnActionMsgArrive(string msg);
	}
}
