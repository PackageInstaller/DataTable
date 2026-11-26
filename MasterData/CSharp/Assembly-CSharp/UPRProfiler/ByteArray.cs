using System.IO;

namespace UPRProfiler;

public class ByteArray
{
	private MemoryStream stream;

	private BinaryWriter writer;

	public ByteArray()
	{
		stream = new MemoryStream();
		writer = new BinaryWriter(stream);
	}

	public void writeByte(byte value)
	{
		writer.Write(value);
	}

	public byte[] GetAllBytes()
	{
		byte[] array = new byte[stream.Length];
		stream.Position = 0L;
		stream.Read(array, 0, (int)stream.Length);
		reset();
		return array;
	}

	public void reset()
	{
		stream.Dispose();
	}
}
