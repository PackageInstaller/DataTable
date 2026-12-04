using System;
using System.Collections.Generic;
using System.IO;

namespace IQIGame.Onigao.HotUpdate;

[Serializable]
public class PatchManifestData
{
	public int version;

	public string patchVersion;

	public List<PatchFileInfo> fileInfoList = new List<PatchFileInfo>();

	public void Write2Binary(BinaryWriter bw)
	{
		foreach (PatchFileInfo fileInfo in fileInfoList)
		{
			PatchFileInfo.ValidateTags(fileInfo.tags, fileInfo.filePath);
		}
		bw.Write('P');
		bw.Write('M');
		bw.Write('D');
		bw.Write('\0');
		bw.Write(version);
		bw.Write(patchVersion);
		bw.Write(fileInfoList.Count);
		for (int i = 0; i < fileInfoList.Count; i++)
		{
			bw.Write(fileInfoList.get_Item(i).filePath);
			bw.Write(fileInfoList.get_Item(i).fileSize);
			bw.Write(fileInfoList.get_Item(i).fileMd5);
			List<int> tags = fileInfoList.get_Item(i).tags;
			bw.Write(tags.Count);
			for (int j = 0; j < tags.Count; j++)
			{
				bw.Write(tags.get_Item(j));
			}
		}
	}

	public void Read4Binary(BinaryReader br)
	{
		char[] array = br.ReadChars(4);
		if (array[0] != 'P' || array[1] != 'M' || array[2] != 'D' || array[3] != '\0')
		{
			throw new InvalidDataException("Patch manifest file header is invalid.");
		}
		version = br.ReadInt32();
		patchVersion = br.ReadString();
		int num = br.ReadInt32();
		fileInfoList.Capacity = num;
		for (int i = 0; i < num; i++)
		{
			PatchFileInfo patchFileInfo = new PatchFileInfo();
			patchFileInfo.filePath = br.ReadString();
			patchFileInfo.fileSize = br.ReadInt64();
			patchFileInfo.fileMd5 = br.ReadString();
			int num2 = br.ReadInt32();
			patchFileInfo.tags = new List<int>(num2);
			for (int j = 0; j < num2; j++)
			{
				patchFileInfo.tags.Add(br.ReadInt32());
			}
			fileInfoList.Add(patchFileInfo);
		}
	}
}
