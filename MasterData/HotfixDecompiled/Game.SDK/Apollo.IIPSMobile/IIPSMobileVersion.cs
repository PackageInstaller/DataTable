namespace Apollo.IIPSMobile
{
	public class IIPSMobileVersion
	{
		private IIPSMobileVersionCallBack mCallback;

		private VersionMgr vMgr;

		private uint mLastErr;

		private List<IIPSMobileVersionCallBack.PackageInfo> packageInfoList = new List<IIPSMobileVersionCallBack.PackageInfo>();

		public IIPSMobileVersionMgrInterface CreateVersionMgr(IIPSMobileVersionCallBackInterface CallbackImp, string config)
		{
			if (vMgr != null)
			{
				vMgr.Reset(packageInfoList);
				return vMgr;
			}
			vMgr = new VersionMgr();
			vMgr.CreateCppVersionManager();
			mCallback = new IIPSMobileVersionCallBack(CallbackImp);
			mCallback.CreateCppVersionInfoCallBack();
			if (packageInfoList != null)
			{
				for (int i = 0; i < packageInfoList.Count; i++)
				{
					vMgr.MgrAddPackageInfo(packageInfoList[i].enable, packageInfoList[i].id, packageInfoList[i].version);
				}
			}
			if (!vMgr.MgrInitVersionManager(mCallback, (uint)config.Length, Encoding.ASCII.GetBytes(config)))
			{
				mLastErr = vMgr.MgrGetVersionMgrLastError();
				return null;
			}
			return vMgr;
		}

		public void DeleteVersionMgr()
		{
			if (vMgr != null)
			{
				vMgr.DeleteCppVersionManager();
				vMgr = null;
			}
			if (mCallback != null)
			{
				mCallback.DeleteCppVersionCallBack();
				mCallback = null;
			}
		}

		public uint GetLastErr()
		{
			return mLastErr;
		}

		public void AddPackageInfo(byte enable, ulong id, string version)
		{
			IIPSMobileVersionCallBack.PackageInfo item = new IIPSMobileVersionCallBack.PackageInfo
			{
				enable = enable,
				id = id,
				version = version
			};
			packageInfoList.Add(item);
		}

		public void Reset()
		{
			packageInfoList.Clear();
		}
	}
}
