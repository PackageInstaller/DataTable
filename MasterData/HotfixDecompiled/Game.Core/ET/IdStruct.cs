namespace ET
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct IdStruct
	{
		public uint Time;

		public int Process;

		public ushort Value;

		public long ToLong()
		{
			if (WrappersManagerImpl.IsPatched(417))
			{
				return WrappersManagerImpl.GetPatch(417).__Gen_Wrap_165(ref this);
			}
			return (long)(0uL | (ulong)Value | (ulong)((long)Process << 16) | ((ulong)Time << 34));
		}

		public IdStruct(uint time, int process, ushort value)
		{
			Process = process;
			Time = time;
			Value = value;
		}

		public IdStruct(long id)
		{
			ulong num = (ulong)id;
			Value = (ushort)(num & 0xFFFF);
			num >>= 16;
			Process = (int)(num & 0x3FFFF);
			num >>= 18;
			Time = (uint)num;
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(418))
			{
				return WrappersManagerImpl.GetPatch(418).__Gen_Wrap_166(ref this);
			}
			return $"process: {Process}, time: {Time}, value: {Value}";
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
