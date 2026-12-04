namespace IQIGame.Onigao.Game;

public class PackageHeader
{
	public int Length;

	public int Messagid;

	public int Order;

	public int HeaderSize => 12;

	public void Init(byte[] bytes, int offset)
	{
		Length = ReadInt(bytes, offset);
		Messagid = ReadInt(bytes, offset + 4);
		Order = ReadInt(bytes, offset + 8);
	}

	public void InitWithoutHeadLength(byte[] bytes, int offset)
	{
		Messagid = ReadInt(bytes, offset);
		Order = ReadInt(bytes, offset + 4);
	}

	public byte[] GetBytes()
	{
		byte[] array = new byte[HeaderSize];
		PutInt(array, 0, Length);
		PutInt(array, 4, Messagid);
		PutInt(array, 8, Order);
		return array;
	}

	private static int ReadInt(byte[] bytes, int offset)
	{
		return 0 | (bytes[offset] & 0xFF) | ((bytes[1 + offset] & 0xFF) << 8) | ((bytes[2 + offset] & 0xFF) << 16) | ((bytes[3 + offset] & 0xFF) << 24);
	}

	private static void PutInt(byte[] bytes, int offset, int value)
	{
		bytes[offset] = (byte)(value & 0xFF);
		bytes[1 + offset] = (byte)((value >> 8) & 0xFF);
		bytes[2 + offset] = (byte)((value >> 16) & 0xFF);
		bytes[3 + offset] = (byte)((value >> 24) & 0xFF);
	}

	public void Clear()
	{
		Length = 0;
		Messagid = 0;
		Order = 0;
	}
}
