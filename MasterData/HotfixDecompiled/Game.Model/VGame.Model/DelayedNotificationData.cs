namespace VGame.Model
{
	public abstract class DelayedNotificationData : IDelayedNotificationData
	{
		public ENotificationScopeType ScopeType { get; set; }

		public ENotificationBlockType BlockType { get; set; }

		public ENotificationCategoryType CategoryType { get; set; }

		public int PriorityInCategory { get; set; }

		protected DelayedNotificationData(ENotificationScopeType scopeType, ENotificationBlockType blockType, ENotificationCategoryType categoryType, int priority = 0)
		{
			((DelayedNotificationData)(this)).ScopeType = (ENotificationScopeType)((int)scopeType);
			((DelayedNotificationData)(this)).BlockType = (ENotificationBlockType)((int)blockType);
			((DelayedNotificationData)(this)).CategoryType = (ENotificationCategoryType)((int)categoryType);
			((DelayedNotificationData)(this)).PriorityInCategory = (priority);
		}
	}
}
