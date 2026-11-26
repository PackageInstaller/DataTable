using System.Collections.Generic;
using System.IO;
using Azur.Core.MMap;

namespace Lens.Gameplay.Managers.WorldScene;

public class WPColliderRuntimeData
{
	private Dictionary<int, int> cellIdToIndex;

	private VString[] prefabPaths;

	private long[] unityObjectBytes;

	private long[] bakeDataBytes;

	public VString GetCellPrefabPath(int cellIndex)
	{
		if (cellIdToIndex.TryGetValue(cellIndex, out var value))
		{
			return prefabPaths[value];
		}
		return default;
	}

	public bool HasCell(int cellIndex)
	{
		return cellIdToIndex.ContainsKey(cellIndex);
	}

	public long GetUnityObjectBytes(int cellIndex)
	{
		if (cellIdToIndex.TryGetValue(cellIndex, out var value))
		{
			return unityObjectBytes[value];
		}
		return 0L;
	}

	public long GetBakeDataBytes(int cellIndex)
	{
		if (cellIdToIndex.TryGetValue(cellIndex, out var value))
		{
			return bakeDataBytes[value];
		}
		return 0L;
	}

	public void Dispose()
	{
		cellIdToIndex = null;
		prefabPaths = null;
	}

	public static WPColliderRuntimeData FromAsset(WPColliderBakeData soData)
	{
		WPColliderRuntimeData wPColliderRuntimeData = new WPColliderRuntimeData();
		int count = soData.CellEntries.Count;
		wPColliderRuntimeData.cellIdToIndex = new Dictionary<int, int>(count);
		wPColliderRuntimeData.prefabPaths = new VString[count];
		wPColliderRuntimeData.unityObjectBytes = new long[count];
		wPColliderRuntimeData.bakeDataBytes = new long[count];
		for (int i = 0; i < count; i++)
		{
			WPColliderBakeData.CellColliderEntry cellColliderEntry = soData.CellEntries.get_Item(i);
			wPColliderRuntimeData.cellIdToIndex.set_Item(cellColliderEntry.CellIndex, i);
			wPColliderRuntimeData.prefabPaths[i] = ToVString(cellColliderEntry.PrefabPath);
			wPColliderRuntimeData.unityObjectBytes[i] = cellColliderEntry.UnityObjectBytes;
			wPColliderRuntimeData.bakeDataBytes[i] = cellColliderEntry.BakeDataBytes;
		}
		return wPColliderRuntimeData;
	}

	public static WPColliderRuntimeData FromPath(string path)
	{
		WPColliderRuntimeData wPColliderRuntimeData = new WPColliderRuntimeData();
		using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		using BinaryReader binaryReader = new BinaryReader(input);
		binaryReader.ReadInt32();
		int num = binaryReader.ReadInt32();
		wPColliderRuntimeData.cellIdToIndex = new Dictionary<int, int>(num);
		wPColliderRuntimeData.prefabPaths = new VString[num];
		wPColliderRuntimeData.unityObjectBytes = new long[num];
		wPColliderRuntimeData.bakeDataBytes = new long[num];
		for (int i = 0; i < num; i++)
		{
			int key = binaryReader.ReadInt32();
			wPColliderRuntimeData.cellIdToIndex.set_Item(key, i);
			wPColliderRuntimeData.prefabPaths[i] = new VString(binaryReader.ReadInt32());
			wPColliderRuntimeData.unityObjectBytes[i] = binaryReader.ReadInt64();
			wPColliderRuntimeData.bakeDataBytes[i] = binaryReader.ReadInt64();
		}
		return wPColliderRuntimeData;
	}

	public static byte[] ToBytes(WPColliderBakeData soData)
	{
		WPColliderRuntimeData wPColliderRuntimeData = FromAsset(soData);
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
		{
			binaryWriter.Write(1);
			int num = wPColliderRuntimeData.prefabPaths.Length;
			binaryWriter.Write(num);
			int[] array = new int[num];
			foreach (KeyValuePair<int, int> item in wPColliderRuntimeData.cellIdToIndex)
			{
				array[item.Value] = item.Key;
			}
			for (int i = 0; i < num; i++)
			{
				binaryWriter.Write(array[i]);
				binaryWriter.Write(wPColliderRuntimeData.prefabPaths[i].key);
				binaryWriter.Write(wPColliderRuntimeData.unityObjectBytes[i]);
				binaryWriter.Write(wPColliderRuntimeData.bakeDataBytes[i]);
			}
		}
		return memoryStream.ToArray();
	}

	private static VString ToVString(string input)
	{
		if (VStringDefine.isBuildingMode)
		{
			return VStringBuilder.AddString("Collider", input);
		}
		return VString.SmartToVString(input);
	}
}
