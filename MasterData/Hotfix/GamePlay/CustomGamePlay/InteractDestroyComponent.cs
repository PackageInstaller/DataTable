using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class InteractDestroyComponent : BaseComponent
{
	public Dictionary<uint, List<uint>> WaitDestroyDic = new Dictionary<uint, List<uint>>();

	public List<uint> RealDeadList = new List<uint>();

	public Dictionary<uint, List<VFXBaseSpawnParam>> WaitVFXDic = new Dictionary<uint, List<VFXBaseSpawnParam>>();

	public void AddInteractDestroyList(uint targetCommandFrame, uint entityID)
	{
		if (!WaitDestroyDic.ContainsKey(targetCommandFrame))
		{
			List<uint> value = CollectionPool<List<uint>, uint>.Get();
			WaitDestroyDic.Add(targetCommandFrame, value);
		}
		WaitDestroyDic[targetCommandFrame].Add(entityID);
	}

	public void AddWaitVFX(uint _targetCommandFrame, VFXBaseSpawnParam _param)
	{
		if (!WaitVFXDic.ContainsKey(_targetCommandFrame))
		{
			List<VFXBaseSpawnParam> value = CollectionPool<List<VFXBaseSpawnParam>, VFXBaseSpawnParam>.Get();
			WaitVFXDic.Add(_targetCommandFrame, value);
		}
		WaitVFXDic[_targetCommandFrame].Add(_param);
	}

	public void RemoveInteractDestroyList(uint targetCommandFrame, uint entityID)
	{
		if (!WaitDestroyDic.ContainsKey(targetCommandFrame) && WaitDestroyDic[targetCommandFrame] != null)
		{
			WaitDestroyDic[targetCommandFrame].Remove(entityID);
		}
	}

	public void ReleaseFrameDestroy(uint _frame)
	{
		if (WaitDestroyDic.TryGetValue(_frame, out List<uint> value))
		{
			CollectionPool<List<uint>, uint>.Release(value);
			WaitDestroyDic.Remove(_frame);
		}
	}

	public void ReleaseFrameVFX(uint _frame)
	{
		if (WaitVFXDic.TryGetValue(_frame, out List<VFXBaseSpawnParam> value))
		{
			CollectionPool<List<VFXBaseSpawnParam>, VFXBaseSpawnParam>.Release(value);
			WaitVFXDic.Remove(_frame);
		}
	}

	public override void OnReset()
	{
		foreach (KeyValuePair<uint, List<uint>> item in WaitDestroyDic)
		{
			List<uint> value = item.Value;
			if (value != null)
			{
				value.Clear();
				CollectionPool<List<uint>, uint>.Release(value);
			}
		}
		WaitDestroyDic.Clear();
		foreach (KeyValuePair<uint, List<VFXBaseSpawnParam>> item2 in WaitVFXDic)
		{
			List<VFXBaseSpawnParam> value2 = item2.Value;
			if (value2 != null)
			{
				CommonObjectPool.Instance().RecycleContainerAllToPool(value2);
				CollectionPool<List<VFXBaseSpawnParam>, VFXBaseSpawnParam>.Release(value2);
			}
		}
		WaitVFXDic.Clear();
		RealDeadList.Clear();
	}
}
