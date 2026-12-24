namespace GCloud.Puffer
{
	public interface IPufferMgrInterface
	{
		bool InitResManager(PufferConfig config, IPufferCallBack cb);

		void UnInitResManager();

		void Update();

		ulong GetFileId(string filePath);

		bool IsFileReady(ulong fileId);

		ulong GetFileSizeCompressed(ulong fileId);

		ulong GetFileSizeDownloaded(ulong fileId);

		ulong DownloadFile(ulong fileId, bool forceDownload, uint priority);

		ulong StartRestoreFiles(uint priority);

		bool RemoveTask(ulong taskId);

		bool SetDLMaxSpeed(ulong maxSpeed);

		bool SetDLMaxTask(uint maxTask);

		bool SetDLMaxDownloadsPerTask(uint maxDownloadsPerTask);

		bool SetDLPollingTime(uint pollingTime);

		bool SetDLGapSize(uint gapSize);

		bool SetTaskPriority(ulong taskId, uint priority);

		double GetCurrentSpeed();

		bool GetBatchDirFileCount(string dir, bool blSubDir, ref uint nTotal);

		ulong DownloadBatchDir(string dir, bool blSubDir, bool forceSync, uint priority);

		ulong DownloadBatchList(List<string> lst, bool forceSync, uint priority);

		bool PauseTask(ulong taskId);

		bool ResumeTask(ulong taskId);

		void SetIOSBGDownloadPufferSettings(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry, uint nMinFileSize, uint nMaxTasks);

		ulong GetBatchDirSizeCompressed(string dir, bool blSubDir);

		ulong GetBatchDirSizeDownloaded(string dir, bool blSubDir);

		bool IsBatchDirReady(string dir, bool blSubDir, ref uint nTotal, ref uint nReady, ref uint nNotReady);

		string GetFileMd5(ulong fileId);

		bool RemoveFile(ulong fileId, PufferRemoveFileMode removeType = PufferRemoveFileMode.Puffer_Remove_File_ALL);

		void DynamicAdjustPufferSystemParameter(SystemParameterKey key, string value);
	}
}
