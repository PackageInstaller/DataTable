namespace VGame.Model
{
	public interface IDelayedNotificationData
	{
		ENotificationScopeType ScopeType { get; set; }

		ENotificationBlockType BlockType { get; set; }

		ENotificationCategoryType CategoryType { get; set; }

		int PriorityInCategory { get; set; }
	}
}
