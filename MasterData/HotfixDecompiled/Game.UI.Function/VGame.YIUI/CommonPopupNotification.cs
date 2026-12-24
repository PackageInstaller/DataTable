namespace VGame.YIUI
{
	public class CommonPopupNotification : DelayedNotificationData
	{
		public CommonPopupData PopupData { get; }

		public CommonPopupNotification(CommonPopupData popupData, ENotificationScopeType scopeType, int priority = 0)
			: base(scopeType, (ENotificationBlockType)ExprUtility.Multiply((-1691519837), (0)), (ENotificationCategoryType)890, priority)
		{
			PopupData = popupData;
		}
	}
}
