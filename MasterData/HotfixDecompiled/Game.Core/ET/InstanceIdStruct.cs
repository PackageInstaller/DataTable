namespace ET
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct InstanceIdStruct
	{
		public uint Time;

		public int Process;

		public uint Value;

		public long ToLong()
		{
			if (WrappersManagerImpl.IsPatched(203))
			{
				return WrappersManagerImpl.GetPatch(203).__Gen_Wrap_97(ref this);
			}
			return (long)(0uL | (ulong)Value | (ulong)((long)Process << 18) | ((ulong)Time << 36));
		}

		public InstanceIdStruct(long id)
		{
			ulong num = (ulong)id;
			Value = (uint)(num & 0x3FFFF);
			num >>= 18;
			Process = (int)(num & 0x3FFFF);
			num >>= 18;
			Time = (uint)num;
		}

		public InstanceIdStruct(uint time, int process, uint value)
		{
			Time = time;
			Process = process;
			Value = value;
		}

		public InstanceIdStruct(int process, uint value)
		{
			Time = 0u;
			Process = process;
			Value = value;
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(419))
			{
				return WrappersManagerImpl.GetPatch(419).__Gen_Wrap_167(ref this);
			}
			return $"process: {Process}, value: {Value} time: {Time}";
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
