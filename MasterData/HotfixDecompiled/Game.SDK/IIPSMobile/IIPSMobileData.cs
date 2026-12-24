namespace IIPSMobile
{
	public class IIPSMobileData
	{
		public IIPSMobileDataMgrInterface CreateDataMgr(string config)
		{
			IIPSMobileDataManager iIPSMobileDataManager = new IIPSMobileDataManager();
			byte[] bytes = Encoding.UTF8.GetBytes(config);
			if (!iIPSMobileDataManager.Init((uint)bytes.Length, bytes))
			{
				return null;
			}
			return iIPSMobileDataManager;
		}
	}
}
