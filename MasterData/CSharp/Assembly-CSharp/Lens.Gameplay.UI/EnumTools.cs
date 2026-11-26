using System;

namespace Lens.Gameplay.UI;

public static class EnumTools
{
	public static bool TryParseEnum<TEnum>(string value, out TEnum result) where TEnum : struct
	{
		try
		{
			result = (TEnum)Enum.Parse(typeof(TEnum), value);
			return true;
		}
		catch
		{
			result = default;
			return false;
		}
	}
}
