namespace VGame.Function
{
	public interface IActivityLifecycleRule
	{
		bool IsCompleted(ActivityData data);

		bool IsVisibleWhenCompleted(ActivityData data);
	}
}
