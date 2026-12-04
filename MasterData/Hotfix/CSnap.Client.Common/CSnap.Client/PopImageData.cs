using System;
using System.IO;

namespace CSnap.Client;

public class PopImageData : IDisposable
{
	public PopImageHeader header;

	public byte[] rawDatas;

	public void Read(byte[] datas)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(datas));
		header = new PopImageHeader();
		header.Read(binaryReader);
		rawDatas = binaryReader.ReadBytes(header.rawDataLen);
		binaryReader.Dispose();
	}

	public void Save(string path, byte[] rawDatas, PopImageHeader header)
	{
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		FileStream fileStream = File.Create(path);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		header.Write(binaryWriter);
		binaryWriter.Write(rawDatas);
		binaryWriter.Dispose();
		fileStream.Dispose();
	}

	public void Dispose()
	{
	}
}
