namespace Framework.Data;

public class GameDataBuffer
{
	private static byte[] dataBuffer = new byte[1024];

	public static byte[] GetBuffer(int bufferLength)
	{
		if (bufferLength > dataBuffer.Length)
		{
			dataBuffer = new byte[bufferLength];
		}
		return dataBuffer;
	}
}
