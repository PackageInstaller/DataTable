namespace FrameSync.Network.Core
{
	public class NetBufferReader : NetBuffer
	{
		public static NetBufferReader DEFAULT = new NetBufferReader();

		public NetBufferReader(byte[] buff = null)
			: base(buff)
		{
			if (buff != null)
			{
				m_len = buff.Length;
			}
		}
	}
}
