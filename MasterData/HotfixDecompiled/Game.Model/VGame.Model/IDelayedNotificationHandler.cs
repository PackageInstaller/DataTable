namespace VGame.Model
{
	public interface IDelayedNotificationHandler
	{
		ETTask Handle(DelayedNotificationComponent comp, IDelayedNotificationData data);
	}
}
