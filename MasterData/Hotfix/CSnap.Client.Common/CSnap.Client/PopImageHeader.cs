using System.IO;
using UnityEngine;

namespace CSnap.Client;

public class PopImageHeader
{
	public int height;

	public int width;

	public bool IsMipMap;

	public bool isReadable;

	public TextureFormat textureFormat;

	public int rawDataLen;

	public void Read(BinaryReader binaryReader)
	{
		height = binaryReader.ReadInt32();
		width = binaryReader.ReadInt32();
		IsMipMap = binaryReader.ReadBoolean();
		isReadable = binaryReader.ReadBoolean();
		textureFormat = (TextureFormat)binaryReader.ReadInt32();
		rawDataLen = binaryReader.ReadInt32();
	}

	public void Write(BinaryWriter binaryWriter)
	{
		binaryWriter.Write(height);
		binaryWriter.Write(width);
		binaryWriter.Write(IsMipMap);
		binaryWriter.Write(isReadable);
		binaryWriter.Write((int)textureFormat);
		binaryWriter.Write(rawDataLen);
	}
}
