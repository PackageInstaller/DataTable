namespace IIPSMobile
{
	public interface IIPSMobileVersionMgrInterface
	{
		bool MgrUnitVersionManager();

		bool MgrSetNextStage(bool goonWork);

		bool MgrCheckAppUpdate();

		void MgrCancelUpdate();

		short MgrGetCurDataVersion();

		uint MgrGetVersionMgrLastError();

		ulong MgrGetMemorySize();

		uint MgrGetActionDownloadSpeed();

		bool MgrPoll();

		void MgrSetIOSBGDownloadAttribute(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry);

		bool MgrGetSubpatchNewVesion(uint subid, string version, ref ulong filesize);

		bool InstallApk(string path);

		void MgrDynamicAdjustDolphinSystemParameter(int key, uint bufferSize, byte[] configBuffer);

		bool MgrGetProgressDetail(ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize);
	}
}
