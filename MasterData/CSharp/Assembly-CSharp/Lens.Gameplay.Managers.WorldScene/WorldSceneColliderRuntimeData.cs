using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.MMap;

namespace Lens.Gameplay.Managers.WorldScene;

public class WorldSceneColliderRuntimeData
{
	public int blockSize;

	private Dictionary<int, int> blockIdToIndex;

	private int[] basePrefabStarts;

	private int[] basePrefabCounts;

	private int[] lgStarts;

	private int[] lgCounts;

	private VString[] lgLayerNames;

	private int[] lgPrefabStarts;

	private int[] lgPrefabCounts;

	private VString[] prefabPaths;

	public bool HasColliderData()
	{
		if (blockIdToIndex != null)
		{
			return blockIdToIndex.Count > 0;
		}
		return false;
	}

	public bool HasBlock(int blockId)
	{
		return blockIdToIndex.ContainsKey(blockId);
	}

	public ReadOnlySpan<VString> GetBlockPrefabPathList(int blockId)
	{
		if (!blockIdToIndex.TryGetValue(blockId, out var value))
		{
			return ReadOnlySpan<VString>.Empty;
		}
		return new ReadOnlySpan<VString>(prefabPaths, basePrefabStarts[value], basePrefabCounts[value]);
	}

	public ReadOnlySpan<VString> GetBlockLayerPrefabPathList(int blockId, VString layerName)
	{
		if (!blockIdToIndex.TryGetValue(blockId, out var value))
		{
			return ReadOnlySpan<VString>.Empty;
		}
		for (int i = 0; i < lgCounts[value]; i++)
		{
			int num = lgStarts[value] + i;
			if (lgLayerNames[num].Equals(layerName))
			{
				return new ReadOnlySpan<VString>(prefabPaths, lgPrefabStarts[num], lgPrefabCounts[num]);
			}
		}
		return ReadOnlySpan<VString>.Empty;
	}

	public void Dispose()
	{
		blockIdToIndex = null;
		basePrefabStarts = null;
		basePrefabCounts = null;
		lgStarts = null;
		lgCounts = null;
		lgLayerNames = null;
		lgPrefabStarts = null;
		lgPrefabCounts = null;
		prefabPaths = null;
	}

	public static WorldSceneColliderRuntimeData FromAsset(WorldSceneColliderSOData soData)
	{
		WorldSceneColliderRuntimeData worldSceneColliderRuntimeData = new WorldSceneColliderRuntimeData();
		worldSceneColliderRuntimeData.blockSize = soData.blockSize;
		int count = soData.blockInfos.Count;
		worldSceneColliderRuntimeData.blockIdToIndex = new Dictionary<int, int>(count);
		worldSceneColliderRuntimeData.basePrefabStarts = new int[count];
		worldSceneColliderRuntimeData.basePrefabCounts = new int[count];
		worldSceneColliderRuntimeData.lgStarts = new int[count];
		worldSceneColliderRuntimeData.lgCounts = new int[count];
		List<VString> list = new List<VString>();
		List<VString> list2 = new List<VString>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		for (int i = 0; i < count; i++)
		{
			ColliderBlockInfo colliderBlockInfo = soData.blockInfos.get_Item(i);
			worldSceneColliderRuntimeData.blockIdToIndex.set_Item(colliderBlockInfo.blockId, i);
			worldSceneColliderRuntimeData.basePrefabStarts[i] = list.Count;
			for (int j = 0; j < colliderBlockInfo.prefabNames.Count; j++)
			{
				list.Add(ToVString(colliderBlockInfo.prefabNames.get_Item(j)));
			}
			worldSceneColliderRuntimeData.basePrefabCounts[i] = colliderBlockInfo.prefabNames.Count;
			worldSceneColliderRuntimeData.lgStarts[i] = list2.Count;
			int num = 0;
			if (colliderBlockInfo.layerPrefabs != null)
			{
				for (int k = 0; k < colliderBlockInfo.layerPrefabs.Count; k++)
				{
					LayerPrefabGroup layerPrefabGroup = colliderBlockInfo.layerPrefabs.get_Item(k);
					list2.Add(ToVString(layerPrefabGroup.layerName));
					list3.Add(list.Count);
					for (int l = 0; l < layerPrefabGroup.prefabNames.Count; l++)
					{
						list.Add(ToVString(layerPrefabGroup.prefabNames.get_Item(l)));
					}
					list4.Add(layerPrefabGroup.prefabNames.Count);
					num++;
				}
			}
			worldSceneColliderRuntimeData.lgCounts[i] = num;
		}
		worldSceneColliderRuntimeData.prefabPaths = list.ToArray();
		worldSceneColliderRuntimeData.lgLayerNames = list2.ToArray();
		worldSceneColliderRuntimeData.lgPrefabStarts = list3.ToArray();
		worldSceneColliderRuntimeData.lgPrefabCounts = list4.ToArray();
		return worldSceneColliderRuntimeData;
	}

	public static WorldSceneColliderRuntimeData FromPath(string path)
	{
		WorldSceneColliderRuntimeData worldSceneColliderRuntimeData = new WorldSceneColliderRuntimeData();
		using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		using BinaryReader binaryReader = new BinaryReader(input);
		binaryReader.ReadInt32();
		worldSceneColliderRuntimeData.blockSize = binaryReader.ReadInt32();
		int num = binaryReader.ReadInt32();
		worldSceneColliderRuntimeData.blockIdToIndex = new Dictionary<int, int>(num);
		worldSceneColliderRuntimeData.basePrefabStarts = new int[num];
		worldSceneColliderRuntimeData.basePrefabCounts = new int[num];
		worldSceneColliderRuntimeData.lgStarts = new int[num];
		worldSceneColliderRuntimeData.lgCounts = new int[num];
		for (int i = 0; i < num; i++)
		{
			int key = binaryReader.ReadInt32();
			worldSceneColliderRuntimeData.blockIdToIndex.set_Item(key, i);
			worldSceneColliderRuntimeData.basePrefabStarts[i] = binaryReader.ReadInt32();
			worldSceneColliderRuntimeData.basePrefabCounts[i] = binaryReader.ReadInt32();
			worldSceneColliderRuntimeData.lgStarts[i] = binaryReader.ReadInt32();
			worldSceneColliderRuntimeData.lgCounts[i] = binaryReader.ReadInt32();
		}
		int num2 = binaryReader.ReadInt32();
		worldSceneColliderRuntimeData.lgLayerNames = new VString[num2];
		worldSceneColliderRuntimeData.lgPrefabStarts = new int[num2];
		worldSceneColliderRuntimeData.lgPrefabCounts = new int[num2];
		for (int j = 0; j < num2; j++)
		{
			worldSceneColliderRuntimeData.lgLayerNames[j] = new VString(binaryReader.ReadInt32());
			worldSceneColliderRuntimeData.lgPrefabStarts[j] = binaryReader.ReadInt32();
			worldSceneColliderRuntimeData.lgPrefabCounts[j] = binaryReader.ReadInt32();
		}
		int num3 = binaryReader.ReadInt32();
		worldSceneColliderRuntimeData.prefabPaths = new VString[num3];
		for (int k = 0; k < num3; k++)
		{
			worldSceneColliderRuntimeData.prefabPaths[k] = new VString(binaryReader.ReadInt32());
		}
		return worldSceneColliderRuntimeData;
	}

	public static byte[] ToBytes(WorldSceneColliderSOData soData)
	{
		WorldSceneColliderRuntimeData worldSceneColliderRuntimeData = FromAsset(soData);
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
		{
			binaryWriter.Write(1);
			binaryWriter.Write(worldSceneColliderRuntimeData.blockSize);
			int num = worldSceneColliderRuntimeData.basePrefabStarts.Length;
			binaryWriter.Write(num);
			int[] array = new int[num];
			foreach (KeyValuePair<int, int> item in worldSceneColliderRuntimeData.blockIdToIndex)
			{
				array[item.Value] = item.Key;
			}
			for (int i = 0; i < num; i++)
			{
				binaryWriter.Write(array[i]);
				binaryWriter.Write(worldSceneColliderRuntimeData.basePrefabStarts[i]);
				binaryWriter.Write(worldSceneColliderRuntimeData.basePrefabCounts[i]);
				binaryWriter.Write(worldSceneColliderRuntimeData.lgStarts[i]);
				binaryWriter.Write(worldSceneColliderRuntimeData.lgCounts[i]);
			}
			int num2 = worldSceneColliderRuntimeData.lgLayerNames.Length;
			binaryWriter.Write(num2);
			for (int j = 0; j < num2; j++)
			{
				binaryWriter.Write(worldSceneColliderRuntimeData.lgLayerNames[j].key);
				binaryWriter.Write(worldSceneColliderRuntimeData.lgPrefabStarts[j]);
				binaryWriter.Write(worldSceneColliderRuntimeData.lgPrefabCounts[j]);
			}
			int num3 = worldSceneColliderRuntimeData.prefabPaths.Length;
			binaryWriter.Write(num3);
			for (int k = 0; k < num3; k++)
			{
				binaryWriter.Write(worldSceneColliderRuntimeData.prefabPaths[k].key);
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
