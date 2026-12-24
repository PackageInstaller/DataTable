namespace VGame.YIUI
{
	public class FacePopupNotification : DelayedNotificationData
	{
		public EGuideType PopupType { get; }

		public FacePopupNotification(EGuideType popupType, ENotificationScopeType scopeType, int priority = 0)
			: base(scopeType, (ENotificationBlockType)(0), (ENotificationCategoryType)ExprUtility.Xor((889763527), (889763139)), priority)
		{
			PopupType = popupType;
		}
	}
}
