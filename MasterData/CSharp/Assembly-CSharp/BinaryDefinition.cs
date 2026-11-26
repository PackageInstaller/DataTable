using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[Serializable]
public class BinaryDefinition
{
	public AvatarDefinition adf;

	public BinaryDefinition(AvatarDefinition Adf)
	{
		adf = Adf;
	}

	public static byte[] ToBinary(BinaryFormatter bf, AvatarDefinition adf)
	{
		using MemoryStream memoryStream = new MemoryStream();
		bf.Serialize(memoryStream, new BinaryDefinition(adf));
		return memoryStream.ToArray();
	}

	public AvatarDefinition FromBinary(byte[] bin, BinaryFormatter bf)
	{
		using MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(bin, 0, bin.Length);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return ((BinaryDefinition)bf.Deserialize(memoryStream)).adf;
	}
}
