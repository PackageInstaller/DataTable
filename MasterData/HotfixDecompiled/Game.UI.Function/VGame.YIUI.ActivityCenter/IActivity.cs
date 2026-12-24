namespace VGame.YIUI.ActivityCenter
{
	public interface IActivity
	{
		void SetActivity(ActivityData data);

		ETTask OnOpen();
	}
}
