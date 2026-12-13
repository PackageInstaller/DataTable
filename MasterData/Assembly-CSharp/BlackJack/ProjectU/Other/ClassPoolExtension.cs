namespace BlackJack.ProjectU.Other;

public static class ClassPoolExtension
{
	public static void Release(this IClassPoolObj _1, bool _1 = true)
	{
		if (_1.creater != null)
		{
			_1.creater.Release(_1, _1);
		}
	}

	public static bool IsReleased(this IClassPoolObj _1)
	{
		if (_1.creater != null)
		{
			return _1.creater.IsReleased(_1);
		}
		return false;
	}
}
