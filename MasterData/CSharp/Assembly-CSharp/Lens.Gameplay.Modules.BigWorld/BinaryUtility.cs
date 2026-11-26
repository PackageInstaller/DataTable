using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Lens.Gameplay.Modules.BigWorld;

public class BinaryUtility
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
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream(bytes);
		object result = binaryFormatter.Deserialize(memoryStream);
		memoryStream.Close();
		return result;
	}
}
