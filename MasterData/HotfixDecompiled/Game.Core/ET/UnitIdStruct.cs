namespace ET
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct UnitIdStruct
	{
		public uint Time;

		public ushort Zone;

		public byte ProcessMode;

		public ushort Value;

		public long ToLong()
		{
			if (WrappersManagerImpl.IsPatched(420))
			{
				return WrappersManagerImpl.GetPatch(420).__Gen_Wrap_168(ref this);
			}
			return (long)(0uL | (ulong)Value | (uint)(ProcessMode << 16) | ((ulong)Zone << 24) | ((ulong)Time << 34));
		}

		public UnitIdStruct(int zone, int process, uint time, ushort value)
		{
			Time = time;
			ProcessMode = (byte)(process % 256);
			Value = value;
			Zone = (ushort)zone;
		}

		public UnitIdStruct(long id)
		{
			ulong num = (ulong)id;
			Value = (ushort)(num & 0xFFFF);
			num >>= 16;
			ProcessMode = (byte)(num & 0xFF);
			num >>= 8;
			Zone = (ushort)(num & 0x3FF);
			num >>= 10;
			Time = (uint)num;
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(421))
			{
				return WrappersManagerImpl.GetPatch(421).__Gen_Wrap_169(ref this);
			}
			return $"ProcessMode: {ProcessMode}, value: {Value} time: {Time}";
		}

		public static int GetUnitZone(long unitId)
		{
			if (WrappersManagerImpl.IsPatched(422))
			{
				return WrappersManagerImpl.GetPatch(422).__Gen_Wrap_170(unitId);
			}
			return (int)((unitId >> 24) & 0x3FF);
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
