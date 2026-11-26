using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.Azur;

public class AppearCondition
{
	public static bool CanAppearAtNight(uint appearValue)
	{
		if (appearValue != 0)
		{
			return BitHelper.GetBit(appearValue, 1) == 1;
		}
		return true;
	}

	public static bool CanAppearAtDaytime(uint appearValue)
	{
		if (appearValue != 0)
		{
			return BitHelper.GetBit(appearValue, 0) == 1;
		}
		return true;
	}
}
