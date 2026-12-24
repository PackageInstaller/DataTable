namespace VGame.Model.Network
{
	public class NetBufferWriter : NetBuffer
	{
		public static NetBufferWriter DEFAULT = new NetBufferWriter();

		public NetBufferWriter(byte[] buff = null)
			: base(buff)
		{
		}
	}
}
