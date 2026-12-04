namespace Net;

public class CryptProcesser : IProcesser
{
	private byte[] _seedBuffer = new byte[4];

	public void Marshal(DoubleEndStream stream, object obj)
	{
		Encrpyt(stream);
	}

	public object Unmarshal(DoubleEndStream stream)
	{
		Decrpyt(stream);
		return null;
	}

	private void Encrpyt(DoubleEndStream stream)
	{
		byte[] buffer = stream.buffer;
		long length = stream.Length;
		if (length != 0L)
		{
			long num = stream.Position + 1;
			_seedBuffer[0] = (byte)(length & 0xFF);
			_seedBuffer[1] = (byte)((length >> 8) & 0xFF);
			_seedBuffer[2] = (byte)((length >> 16) & 0xFF);
			_seedBuffer[3] = (byte)((length >> 24) & 0xFF);
			byte b = 0;
			byte b2 = 0;
			for (int i = 0; i < length; i++)
			{
				b %= 4;
				byte b3 = (byte)((buffer[num + i] ^ _seedBuffer[b]) + b2);
				b++;
				b2 = (buffer[num + i] = b3);
			}
		}
	}

	private void Decrpyt(DoubleEndStream stream)
	{
		byte[] buffer = stream.buffer;
		long num = stream.Length - stream.Position;
		if (num != 0L)
		{
			long position = stream.Position;
			_seedBuffer[0] = (byte)(num & 0xFF);
			_seedBuffer[1] = (byte)((num >> 8) & 0xFF);
			_seedBuffer[2] = (byte)((num >> 16) & 0xFF);
			_seedBuffer[3] = (byte)((num >> 24) & 0xFF);
			byte b = 0;
			byte b2 = 0;
			for (int i = 0; i < num; i++)
			{
				b %= 4;
				byte b3 = buffer[position + i];
				byte b4 = (byte)((b3 - b2) ^ _seedBuffer[b]);
				b++;
				b2 = b3;
				buffer[position + i] = b4;
			}
		}
	}
}
