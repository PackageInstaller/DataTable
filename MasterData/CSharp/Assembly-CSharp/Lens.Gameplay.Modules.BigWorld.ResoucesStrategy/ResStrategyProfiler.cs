namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ResStrategyProfiler
{
	private static ResStrategyProfilerWindow s_WindowInstance;

	public static void ShowWindow()
	{
		if (s_WindowInstance == null)
		{
			s_WindowInstance = ResStrategyProfilerWindow.Create();
		}
		if (s_WindowInstance != null)
		{
			s_WindowInstance.Show();
		}
	}

	public static void CloseWindow()
	{
		if (s_WindowInstance != null)
		{
			s_WindowInstance.Close();
			s_WindowInstance = null;
		}
	}

	public static bool IsWindowOpen()
	{
		if (s_WindowInstance != null)
		{
			return s_WindowInstance.IsOpen();
		}
		return false;
	}
}
