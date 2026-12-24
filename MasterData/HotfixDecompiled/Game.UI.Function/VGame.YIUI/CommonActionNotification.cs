namespace VGame.YIUI
{
	public class CommonActionNotification : DelayedNotificationData
	{
		public System.Action Callback { get; }

		public CommonActionNotification(System.Action callback, ENotificationScopeType scopeType, ENotificationCategoryType categoryType, ENotificationBlockType blockType = ENotificationBlockType.NoBlock, int priority = 0)
			: base(scopeType, blockType, categoryType, priority)
		{
			Callback = callback;
		}
	}
}
