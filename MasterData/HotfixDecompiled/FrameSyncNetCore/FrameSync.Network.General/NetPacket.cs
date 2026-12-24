namespace FrameSync.Network.General
{
	public class NetPacket
	{
		internal int SentSize;

		public readonly byte[] Bytes;

		public bool IsSent => SentSize == Bytes.Length;

		public NetPacket(byte[] bytes)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			Bytes = bytes;
		}
	}
}
