using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSResCache
{
	[HideInInspector]
	public long ResSize;

	public ModuleMask ModuleMask = new ModuleMask();

	public List<DRSResData> ResData = new List<DRSResData>();

	public Dictionary<Object, DRSResData> ResDataMap = new Dictionary<Object, DRSResData>();

	public float MB => DebugUtils.ByteToMB(ResSize);

	public void AddObject(Object obj, ModuleFlag moduleFlag)
	{
		if (ResDataMap.TryGetValue(obj, out var value))
		{
			value.ModuleMask.AddModule(moduleFlag);
			return;
		}
		long resSize = ResSizeHelper.GetResSize(obj);
		value = new DRSResData();
		value.ResSize = resSize;
		value.ModuleMask.AddModule(moduleFlag);
		value.Obj = obj;
		value.Name = obj.name;
		value.ObjType = obj.GetType();
		ResData.Add(value);
		ResDataMap.Add(obj, value);
		ResSize += resSize;
		ModuleMask.AddModule(moduleFlag);
	}

	public void AppendCache(DRSResCache other)
	{
		foreach (DRSResData resDatum in other.ResData)
		{
			AddObject(resDatum.Obj, resDatum.ModuleMask.Flags);
		}
	}

	public void RefreshSize()
	{
		ResSize = 0L;
		foreach (DRSResData resDatum in ResData)
		{
			ResSize += resDatum.ResSize;
		}
	}

	public void RefreshModule()
	{
		ModuleMask.Clear();
		foreach (DRSResData resDatum in ResData)
		{
			ModuleMask.AddModule(resDatum.ModuleMask.Flags);
		}
	}
}
