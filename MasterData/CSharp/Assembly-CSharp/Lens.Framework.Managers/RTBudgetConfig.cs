namespace Lens.Framework.Managers;

public static class RTBudgetConfig
{
	public static long TotalMemoryLimit
	{
		get
		{
			if (!AppConfigManager.IsMobilePlatformForUI)
			{
				return 1073741824L;
			}
			return 157286400L;
		}
	}
}
