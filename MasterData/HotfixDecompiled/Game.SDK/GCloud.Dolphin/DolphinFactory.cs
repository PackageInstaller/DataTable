namespace GCloud.Dolphin
{
	public class DolphinFactory
	{
		private DolphinMgrImp mDolphinMgr;

		private DolphinCallBackInterface mCallBackImp;

		private DolphinDateInterface mDateMgr;

		public DolphinMgrInterface CreateDolphinMgr(DolphinCallBackInterface callBackImp, DolphinDateInterface dateMgr)
		{
			if (callBackImp == null || dateMgr == null)
			{
				return null;
			}
			if (mDolphinMgr != null)
			{
				return mDolphinMgr;
			}
			mDolphinMgr = new DolphinMgrImp();
			mCallBackImp = callBackImp;
			mDolphinMgr.SetCallBack(mCallBackImp);
			mDateMgr = dateMgr;
			mDolphinMgr.SetDateMgr(mDateMgr);
			return mDolphinMgr;
		}

		public DolphinMgrInterface GetDolphinMgr()
		{
			return mDolphinMgr;
		}
	}
}
