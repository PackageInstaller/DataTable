namespace GCloud.Puffer
{
	public interface IPufferCallBack
	{
		void OnInitReturn(bool isSuccess, uint errorCode);

		void OnInitProgress(PufferInitStage stage, ulong nowSize, ulong totalSize);

		void OnDownloadReturn(ulong taskId, ulong fileid, bool isSuccess, uint errorCode);

		void OnDownloadProgress(ulong taskId, ulong nowSize, ulong totalSize);

		void OnRestoreReturn(bool isSuccess, uint errorCode);

		void OnRestoreProgress(PufferRestoreStage stage, ulong nowSize, ulong totalSize);

		void OnDownloadBatchReturn(ulong batchTaskId, ulong fileid, bool isSuccess, uint errorCode, PufferBatchDownloadType batchType, string strRet);

		void OnDownloadBatchProgress(ulong batchTaskId, ulong nowSize, ulong totalSize);

		void OnPufferFileListItem(string fileName, PufferFileListStatus st);

		void OnExtractProgress(ulong taskId, ulong nowSize, ulong totalSize);

		void OnVersionInfo(PufferVersionInfo versinInfo);
	}
}
