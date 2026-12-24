namespace GCloud.Dolphin
{
	public interface DolphinMgrInterface
	{
		bool InitUpdateMgr(UpdateInitInfo updateInfo, bool needFirstExtract, StringInitType strType = StringInitType.Chinese);

		bool UninitUpdateMgr();

		bool StartUpdateService();

		bool Continue();

		bool StopUpdateService();

		void DriveUpdateService();

		uint GetCurrentDownSpeed();

		void SetNeedFirstExtract(bool needFirstExtract);

		void SetIOSBGDownloadAttribute(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry);

		void DynamicAdjustDolphinSystemParameter(SystemParameterKey key, string value);

		bool GetSubpatchNewVersion(uint subid, string version, ref ulong filesize);

		bool GetProgressDetail(ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize);
	}
}
