namespace IIPSMobile
{
	public class IIPSMobilePuffer
	{
		public static IIPSMobilePufferInterface CreateIIPSMobilePufferMgr()
		{
			IIPSMobilePufferPlugin iIPSMobilePufferPlugin = new IIPSMobilePufferPlugin();
			iIPSMobilePufferPlugin.CreateCppPufferMgr();
			return iIPSMobilePufferPlugin;
		}

		public static void DestroyIIPSMobilePufferMgr(IIPSMobilePufferInterface mgr)
		{
			if (mgr != null)
			{
				((IIPSMobilePufferPlugin)mgr)?.DestoryCppPufferMgr();
			}
		}
	}
}
