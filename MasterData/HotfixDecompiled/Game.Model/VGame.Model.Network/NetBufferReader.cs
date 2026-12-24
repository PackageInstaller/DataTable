namespace VGame.Model.Network
{
	public class NetBufferReader : NetBuffer
	{
		public static NetBufferReader DEFAULT = new NetBufferReader();

		public NetBufferReader(byte[] buff = null)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_len = buff.Length;
					return;
				}
				base..ctor(buff);
				if (buff != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
