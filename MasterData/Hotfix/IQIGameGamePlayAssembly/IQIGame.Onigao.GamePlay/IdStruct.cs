using System.Runtime.InteropServices;

namespace IQIGame.Onigao.GamePlay;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct IdStruct
{
	public uint Time;

	public int Process;

	public ushort Value;

	public long ToLong()
	{
		return (long)(0uL | (ulong)Value | (ulong)((long)Process << 16) | ((ulong)Time << 34));
	}

	public long ToBaseID()
	{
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
		return $"process: {Process}, time: {Time}, value: {Value}";
	}
}
