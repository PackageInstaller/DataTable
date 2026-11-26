namespace Lens.Gameplay.Modules.BigWorld;

public static class WorldDegradeParam
{
	public const int Silent = 0;

	public const int Full = 100;

	public static int Clamp(int param)
	{
		if (param < 0)
		{
			return 0;
		}
		if (param > 100)
		{
			return 100;
		}
		return param;
	}
}
