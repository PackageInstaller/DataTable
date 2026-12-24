namespace Apollo.IIPSMobile
{
	public interface IIPSMobileVersionMgrInterface
	{
		void Reset(List<IIPSMobileVersionCallBack.PackageInfo> infos);

		bool MgrUnitVersionManager();

		bool MgrSetNextStage(bool goonWork);

		void MgrSetEnableP2p(bool enablePcdnP2p);

		bool MgrCheckAppUpdate();

		void MgrCancelUpdate();

		short MgrGetCurDataVersion();

		uint MgrGetVersionMgrLastError();

		ulong MgrGetMemorySize();

		uint MgrGetActionDownloadSpeed();

		bool MgrPoll();

		bool MgrGetSubpatchNewVesion(uint subid, string version, ref ulong filesize);

		bool InstallApk(string path);

		bool MgrGetProgressDetail(ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize);

		void MgrDynamicAdjustDolphinSystemParameter(SystemParameterKey key, string value);
	}
}
