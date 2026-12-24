namespace IIPSMobile
{
	public interface IIPSMobilePufferInterface
	{
		bool PufferPluginInit(IIPSMobilePufferCallbackInterface cb, string config);

		void PufferPluginUninit();

		void PufferPluginUpdate();

		ulong PufferPluginGetFileId(string filepath);

		bool PufferPluginIsFileReady(ulong fileId);

		ulong PufferPluginGetFileSizeCompressed(ulong fileId);

		ulong PufferPluginGetFileSizeDownloaded(ulong fileId);

		ulong PufferPluginDownloadFile(ulong fileId, bool forceSync, uint priority);

		ulong PufferPluginStartRestoreFiles(uint priority);

		bool PufferPluginRemoveTask(ulong taskId);

		bool PufferPluginSetImmDLMaxSpeed(ulong maxSpeed);

		bool PufferPluginSetImmDLMaxTask(uint maxTask);

		bool PufferPluginSetImmDLMaxDownloadsPerTask(uint maxDownloadsPerTask);

		bool PufferPluginSetImmDLPollingTime(uint pollingTime);

		bool PufferPluginSetImmDLGapSize(uint gapSize);

		bool PufferPluginSetTaskPriority(ulong taskId, uint priority);

		double PufferPluginGetCurrentSpeed();

		bool PufferPluginGetBatchDirFileCount(string dir, bool blSubDir, ref uint nTotal);

		ulong PufferPluginDownloadBatchDir(string dir, bool blSubDir, bool forceSync, uint priority);

		void PufferPluginPrepare4DownloadBatchList();

		bool PufferPluginAddBatchListItem(ulong fileId);

		ulong PufferPluginDownloadBatchList(bool forceSync, uint priority);

		bool PufferPluginPauseTask(ulong taskId);

		bool PufferPluginResumeTask(ulong taskId);

		void PufferPluginSetIOSBGDownloadPufferSettings(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry, uint nMinFileSize, uint nMaxTasks);

		ulong PufferPluginGetBatchDirSizeCompressed(string dir, bool blSubDir);

		ulong PufferPluginGetBatchDirSizeDownloaded(string dir, bool blSubDir);

		bool PufferPluginIsBatchDirReady(string dir, bool blSubDir, ref uint nTotal, ref uint nReady, ref uint nNotReady);

		string PufferPluginGetFileMd5(ulong fileId);

		bool PufferPluginRemoveFile(ulong fileId, uint removeType);

		bool PufferPluginSetFileStatus(ulong fileId, uint status, string md5);

		void PufferPluginDynamicAdjustSystemParameter(int key, string value);
	}
}
