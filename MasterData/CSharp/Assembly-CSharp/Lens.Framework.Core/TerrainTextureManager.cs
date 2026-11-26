using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Core;

public class TerrainTextureManager
{
	private class TerrainSlot
	{
		public int Slot;

		public float UploadTime;
	}

	private struct GPUToOverride
	{
		public Vector2Int id;

		public int slot;

		public float time;
	}

	private int _size;

	private Dictionary<Vector2Int, TerrainSlot> detailOnGPU = new Dictionary<Vector2Int, TerrainSlot>();

	private Dictionary<Vector2Int, TerrainSlot> fallbackOnGPU = new Dictionary<Vector2Int, TerrainSlot>();

	private List<Vector2Int> needUpload = new List<Vector2Int>();

	private List<Vector3Int> onGPUTexRemoveList = new List<Vector3Int>();

	private List<GPUToOverride> texOnGPUToOverride = new List<GPUToOverride>();

	public TerrainTextureManager(int size)
	{
		_size = size;
		for (int i = 0; i < size; i++)
		{
			Vector2Int key = new Vector2Int(i, int.MaxValue);
			TerrainSlot value = new TerrainSlot
			{
				Slot = i,
				UploadTime = 0f
			};
			detailOnGPU.Add(key, value);
		}
	}

	public int GetTerrainSlot(Vector2Int id, int lod, int maxLod)
	{
		TerrainSlot value2;
		if (lod == maxLod)
		{
			if (fallbackOnGPU.TryGetValue(id, out var value))
			{
				return value.Slot;
			}
		}
		else if (detailOnGPU.TryGetValue(id, out value2))
		{
			return value2.Slot;
		}
		return 0;
	}

	private static bool IsTerrainOnGPU(Vector2Int id, Dictionary<Vector2Int, TerrainSlot> terrainsOnGPU)
	{
		return terrainsOnGPU.ContainsKey(id);
	}

	private bool IsTerrainInRequest(Vector2Int t, HashSet<Vector2Int> requests)
	{
		return requests.Contains(t);
	}

	private void RequestTexture(HashSet<Vector2Int> requests, List<TerrainMapSlotAndId> fillLoadDetailSlotAndId)
	{
		fillLoadDetailSlotAndId.Clear();
		needUpload.Clear();
		onGPUTexRemoveList.Clear();
		texOnGPUToOverride.Clear();
		foreach (Vector2Int request in requests)
		{
			if (!IsTerrainOnGPU(request, detailOnGPU))
			{
				needUpload.Add(request);
			}
		}
		foreach (KeyValuePair<Vector2Int, TerrainSlot> item2 in detailOnGPU)
		{
			if (!IsTerrainInRequest(item2.Key, requests))
			{
				GPUToOverride item = new GPUToOverride
				{
					id = item2.Key,
					slot = item2.Value.Slot,
					time = item2.Value.UploadTime
				};
				texOnGPUToOverride.Add(item);
			}
		}
		foreach (Vector2Int item3 in needUpload)
		{
			float num = float.MaxValue;
			int index = 0;
			for (int i = 0; i < texOnGPUToOverride.Count; i++)
			{
				GPUToOverride gPUToOverride = texOnGPUToOverride.get_Item(i);
				if (gPUToOverride.time < num)
				{
					index = i;
					num = gPUToOverride.time;
				}
			}
			GPUToOverride gPUToOverride2 = texOnGPUToOverride.get_Item(index);
			texOnGPUToOverride.RemoveAt(index);
			int slot = gPUToOverride2.slot;
			detailOnGPU.Remove(gPUToOverride2.id);
			TerrainSlot terrainSlot = new TerrainSlot();
			terrainSlot.UploadTime = Time.unscaledTime;
			terrainSlot.Slot = slot;
			detailOnGPU.set_Item(item3, terrainSlot);
			fillLoadDetailSlotAndId.Add(new TerrainMapSlotAndId
			{
				Slot = terrainSlot.Slot,
				ID = item3
			});
		}
	}

	public void RequestDetailTexture(HashSet<Vector2Int> requests, List<TerrainMapSlotAndId> fillLoadDetailSlotAndId)
	{
		if (requests.Count > _size)
		{
			throw new Exception("GPUTerrain: Requested more textures than avaliable");
		}
		RequestTexture(requests, fillLoadDetailSlotAndId);
	}

	public void Clear()
	{
	}
}
