namespace FrameSync.Network.Core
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
