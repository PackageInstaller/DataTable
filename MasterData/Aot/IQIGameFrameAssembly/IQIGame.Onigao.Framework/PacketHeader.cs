namespace IQIGame.Onigao.Framework;

public class PacketHeader : IConcurrentReusableClass
{
	public int PacketLength { get; set; }

	public void OnReset()
	{
		PacketLength = 0;
	}
}
