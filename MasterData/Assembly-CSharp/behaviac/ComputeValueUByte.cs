namespace behaviac;

public class ComputeValueUByte : IComputeValue<byte>, IComputeValue
{
	public byte _0024yzc(byte p1, byte p2)
	{
		return (byte)(p1 + p2);
	}

	public byte _0024Yzc(byte p1, byte p2)
	{
		return (byte)(p1 - p2);
	}

	public byte _0024zzc(byte p1, byte p2)
	{
		return (byte)(p1 * p2);
	}

	public byte _0024Zzc(byte p1, byte p2)
	{
		return (byte)(p1 / p2);
	}
}
