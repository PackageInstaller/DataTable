using System;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public static class EnumExtensions
{
	public static bool HasFlagSet(this Enum self, Enum flag)
	{
		if (self.GetType() != flag.GetType())
		{
			throw new ArgumentException("HasFlag : Flag is not of the type of Enum");
		}
		ulong num = Convert.ToUInt64(self);
		ulong num2 = Convert.ToUInt64(flag);
		return (num & num2) == num2;
	}
}
