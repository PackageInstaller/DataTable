using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Lens.Gameplay.World;

public class BinaryHelper
{
	public static byte[] Serialize(object obj)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, obj);
		byte[] buffer = memoryStream.GetBuffer();
		memoryStream.Close();
		return buffer;
	}

	public static object Deserialize(byte[] bytes)
	{
		object result = null;
		if (bytes != null)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream(bytes);
			result = binaryFormatter.Deserialize(memoryStream);
			memoryStream.Close();
		}
		return result;
	}

	public static T Deserialize<T>(byte[] bytes)
	{
		object obj = null;
		if (bytes != null)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream(bytes);
			obj = binaryFormatter.Deserialize(memoryStream);
			memoryStream.Close();
		}
		return (T)obj;
	}
}
