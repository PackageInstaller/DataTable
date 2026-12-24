namespace GUA
{
	public interface IPushService
	{
		event OnResultHandler<GUABaseResult> PushBaseResultEvents;

		event OnResultHandler<GUAPushResult> PushNotificationEvents;

		void RegisterPush(string channel, string account = "");

		void UnregisterPush(string channel);

		void SetTag(string channel, string tag);

		void DeleteTag(string channel, string tag);

		void AddLocalNotification(string channel, GUALocalNotification localNotification);

		void ClearLocalNotifications(string channel);

		void SetAccount(string channel, string account);

		void DeleteAccount(string channel, string account);
	}
}
