namespace Apollo.IIPSMobile
{
	public interface IIPSMobileVersionCallBackInterface
	{
		byte OnGetNewVersionInfo(IIPSMobileVersionCallBack.VERSIONINFO newVersionInfo, string fileinfo);

		void OnProgress(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, ulong totalSize, ulong nowSize);

		void OnProgressDetail(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, int file_info, ulong totalSize, ulong nowSize);

		void OnError(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, uint errorCode, string errorId);

		void OnSuccess();

		byte OnNoticeInstallApk(string path);

		byte OnNoticeNextAction(IIPSMobileVersionCallBack.NOTICEACTIONTYPE type);

		byte OnActionMsg(string msg);
	}
}
