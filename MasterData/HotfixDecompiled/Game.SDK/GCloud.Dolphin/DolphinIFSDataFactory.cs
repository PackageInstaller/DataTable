namespace GCloud.Dolphin
{
	public class DolphinIFSDataFactory
	{
		private IDolphinIFSDataInterface mDolphinDataIfsMgr;

		public IDolphinIFSDataInterface CreateDolphinDataMgr()
		{
			mDolphinDataIfsMgr = new DolphinIFSDataImp();
			return mDolphinDataIfsMgr;
		}
	}
}
