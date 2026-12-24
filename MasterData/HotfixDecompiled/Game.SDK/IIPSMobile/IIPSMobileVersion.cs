namespace IIPSMobile
{
	public class IIPSMobileVersion
	{
		private IIPSMobileVersionCallBack mCallback;

		private VersionMgr vMgr;

		private uint mLastErr;

		public IIPSMobileVersionMgrInterface CreateVersionMgr(IIPSMobileVersionCallBackInterface CallbackImp, string config)
		{
			if (vMgr != null)
			{
				return vMgr;
			}
			vMgr = new VersionMgr();
			vMgr.CreateCppVersionManager();
			mCallback = new IIPSMobileVersionCallBack(CallbackImp);
			mCallback.CreateCppVersionInfoCallBack();
			byte[] bytes = Encoding.UTF8.GetBytes(config);
			if (!vMgr.MgrInitVersionManager(mCallback, (uint)bytes.Length, bytes))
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
				vMgr.MgrUnitVersionManager();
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
	}
}
