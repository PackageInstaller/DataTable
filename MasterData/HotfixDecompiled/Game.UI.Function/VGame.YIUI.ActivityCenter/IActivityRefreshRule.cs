namespace VGame.YIUI.ActivityCenter
{
	internal interface IActivityRefreshRule
	{
		void Sync(List<ActivityData> activities);

		void Release();
	}
}
