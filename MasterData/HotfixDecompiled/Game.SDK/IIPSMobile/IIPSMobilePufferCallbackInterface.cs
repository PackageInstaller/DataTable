namespace IIPSMobile
{
	public interface IIPSMobilePufferCallbackInterface
	{
		void OnPufferInitReturn(bool isSuccess, uint errorCode);

		void OnPufferInitProgress(uint stage, ulong nowSize, ulong totalSize);

		void OnPufferDownloadReturn(ulong taskId, ulong fileid, bool isSuccess, uint errorCode);

		void OnPufferDownloadProgress(ulong taskId, ulong nowSize, ulong totalSize);

		void OnPufferRestoreReturn(bool isSuccess, uint errorCode);

		void OnPufferRestoreProgress(uint stage, ulong nowSize, ulong totalSize);

		void OnPufferDownloadBatchReturn(ulong batchTaskId, ulong fileid, bool isSuccess, uint errorCode, uint batchType, string strRet);

		void OnPufferDownloadBatchProgress(ulong batchTaskId, ulong nowSize, ulong totalSize);

		void OnPufferDownloadIOSBackgroundDone();

		void OnPufferFileListItem(string strFileName, uint fileStatus);

		void OnPufferExtractProgress(ulong taskId, ulong nowSize, ulong totalSize);

		void OnPufferVersionInfo(IIPSPufferPluginCallBack.VERSIONINFO versionInfo, string strCustom, string strDesc);
	}
}
