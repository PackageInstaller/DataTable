namespace VGame.YIUI
{
	public class PresentationSequenceNotification : DelayedNotificationData
	{
		public PresentationSequence Sequence { get; }

		public PresentationSequenceNotification(PresentationSequence sequence, ENotificationScopeType scopeType, ENotificationCategoryType categoryType, int priority = 0)
			: base(scopeType, (ENotificationBlockType)(0), categoryType, priority)
		{
			Sequence = sequence;
		}
	}
}
