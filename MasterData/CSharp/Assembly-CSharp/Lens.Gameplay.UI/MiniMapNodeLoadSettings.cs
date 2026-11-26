namespace Lens.Gameplay.UI;

public static class MiniMapNodeLoadSettings
{
	private static bool s_modeChanged;

	public static bool IsAsync { get; private set; } = true;

	public static void SetAsync(bool asyncLoad)
	{
		if (IsAsync != asyncLoad)
		{
			IsAsync = asyncLoad;
			s_modeChanged = true;
		}
	}

	public static bool ConsumeModeChanged()
	{
		if (!s_modeChanged)
		{
			return false;
		}
		s_modeChanged = false;
		return true;
	}
}
