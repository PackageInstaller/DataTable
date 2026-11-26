using System.Collections.Generic;
using System.IO;

namespace Lens.Gameplay.Managers.WorldScene.WP;

public class PrefabCellData
{
	public Dictionary<int, List<int>> CellPrefabIndexList = new Dictionary<int, List<int>>();

	private const int Version = 0;

	public byte[] Serialize()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(0);
		binaryWriter.Write(CellPrefabIndexList.Count);
		foreach (KeyValuePair<int, List<int>> cellPrefabIndex in CellPrefabIndexList)
		{
			binaryWriter.Write(cellPrefabIndex.Key);
			binaryWriter.Write(cellPrefabIndex.Value.Count);
			for (int i = 0; i < cellPrefabIndex.Value.Count; i++)
			{
				binaryWriter.Write(cellPrefabIndex.Value.get_Item(i));
			}
		}
		return memoryStream.ToArray();
	}

	public void Deserialize(byte[] data)
	{
		CellPrefabIndexList.Clear();
		using MemoryStream input = new MemoryStream(data);
		using BinaryReader binaryReader = new BinaryReader(input);
		binaryReader.ReadInt32();
		int num = binaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			int key = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			List<int> list = new List<int>(num2);
			for (int j = 0; j < num2; j++)
			{
				list.Add(binaryReader.ReadInt32());
			}
			CellPrefabIndexList.set_Item(key, list);
		}
	}
}
