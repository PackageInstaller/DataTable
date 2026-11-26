using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;

public class BrgAoiDatas
{
	public BrgRenderer_FillAoi _aoiBrgRenderer;

	public NativeHashMap<int, int> _aoiObjIdToTrsIndex;

	public NativeList<RangeFilter> _aoiRangeFilterList;

	public NativeList<RangeFilter> _aoiRangeFilterUniqList;

	public NativeList<AoiPrototype> _aoiPrototypes;

	public NativeList<LodData> _aoiLods;

	public NativeList<RendererData> _aoiRenderers;

	public NativeList<SubRendererData> _aoiSubRendererDatas;

	public NativeList<AoiInstObj> _aoiObjs;

	public bool GetAoiFilterIndex(int aoiObjId, out int rangeFilterIndex)
	{
		if (aoiObjId < 0)
		{
			rangeFilterIndex = 0;
			return false;
		}
		if (!_aoiObjIdToTrsIndex.IsCreated || !_aoiObjIdToTrsIndex.TryGetValue(aoiObjId, out var item) || !_aoiObjs.IsCreated || item < 0 || item >= _aoiObjs.Length)
		{
			rangeFilterIndex = 0;
			return false;
		}
		int aoiPrototypeId = _aoiObjs.get_Item(item).aoiPrototypeId;
		if (!_aoiPrototypes.IsCreated || aoiPrototypeId < 0 || aoiPrototypeId >= _aoiPrototypes.Length)
		{
			rangeFilterIndex = 0;
			return false;
		}
		rangeFilterIndex = _aoiPrototypes.get_Item(aoiPrototypeId).instObj.rangeFilterIndex;
		if (rangeFilterIndex < 0)
		{
			return false;
		}
		return true;
	}

	public Vector3 GetPosition(int aoiObjId, out int slot, out int rangeFilterIndex)
	{
		slot = -1;
		rangeFilterIndex = 0;
		if (!_aoiObjs.IsCreated || !GetAoiFilterIndex(aoiObjId, out rangeFilterIndex))
		{
			return Vector3.zero;
		}
		if (_aoiObjIdToTrsIndex.TryGetValue(aoiObjId, out slot) && slot >= 0 && slot < _aoiObjs.Length)
		{
			float3 position = _aoiObjs.get_Item(slot).position;
			return new Vector3(position.x, position.y, position.z);
		}
		return Vector3.zero;
	}

	public Vector3 GetPosition(int rangeFilterIndex, int slot)
	{
		if (!_aoiObjs.IsCreated || slot < 0 || slot >= _aoiObjs.Length)
		{
			return Vector3.zero;
		}
		float3 position = _aoiObjs.get_Item(slot).position;
		return new Vector3(position.x, position.y, position.z);
	}

	public void SyncToGPU()
	{
		if (_aoiBrgRenderer != null)
		{
			_aoiBrgRenderer.UpdateBuffer();
		}
	}
}
