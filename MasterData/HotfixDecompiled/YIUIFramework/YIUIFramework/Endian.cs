namespace YIUIFramework
{
	public static class Endian
	{
		[IDTag(0)]
		public static ushort ReverseBytes(ushort value)
		{
			if (WrappersManagerImpl.IsPatched(2437))
			{
				return WrappersManagerImpl.GetPatch(2437).__Gen_Wrap_456(value);
			}
			return (ushort)(((value & 0xFF) << 8) | ((value & 0xFF00) >>> 8));
		}

		[IDTag(1)]
		public static uint ReverseBytes(uint value)
		{
			if (WrappersManagerImpl.IsPatched(2438))
			{
				return WrappersManagerImpl.GetPatch(2438).__Gen_Wrap_457(value);
			}
			return ((value & 0xFF) << 24) | ((value & 0xFF00) << 8) | ((value & 0xFF0000) >> 8) | ((value & 0xFF000000u) >> 24);
		}

		[IDTag(2)]
		public static ulong ReverseBytes(ulong value)
		{
			if (WrappersManagerImpl.IsPatched(2439))
			{
				return WrappersManagerImpl.GetPatch(2439).__Gen_Wrap_458(value);
			}
			return ((value & 0xFF) << 56) | ((value & 0xFF00) << 40) | ((value & 0xFF0000) << 24) | ((value & 0xFF000000u) << 8) | ((value & 0xFF00000000L) >> 8) | ((value & 0xFF0000000000L) >> 24) | ((value & 0xFF000000000000L) >> 40) | ((value & 0xFF00000000000000uL) >> 56);
		}
	}
}
