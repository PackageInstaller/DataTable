using System.IO;
using ProtoBuf;

namespace Azur.Gameplay.WorldPlayable;

internal static class PlayableArchivePersistenceSerializer
{
	public static void Decode(object info, in byte[] bytes)
	{
		if (info == null || bytes == null || bytes.Length == 0)
		{
			return;
		}
		using MemoryStream source = new MemoryStream(bytes);
		Serializer.NonGeneric.Merge(source, info);
	}

	public static byte[] Encode(object info)
	{
		if (info == null)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		Serializer.NonGeneric.Serialize(memoryStream, info);
		return memoryStream.ToArray();
	}
}
