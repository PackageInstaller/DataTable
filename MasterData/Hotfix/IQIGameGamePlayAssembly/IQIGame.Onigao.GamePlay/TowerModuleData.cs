using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class TowerModuleData
{
	public Dictionary<int, int> towerFloor { get; set; }

	public Dictionary<int, int> openedTowerFloorMax { get; set; }

	public Dictionary<int, List<TowerLayerData>> towerLayers { get; set; }

	public static TowerModuleData Create(Dictionary<int, int> towerFloor)
	{
		TowerModuleData towerModuleData = new TowerModuleData();
		towerModuleData.Init(towerFloor);
		return towerModuleData;
	}

	private void Init(Dictionary<int, int> towerFloor)
	{
		this.towerFloor = towerFloor;
		towerLayers = new Dictionary<int, List<TowerLayerData>>();
		foreach (CfgTowerFloor data in TableCenter.towerFloor.DataList)
		{
			if (data.Unlock == 1)
			{
				TowerLayerData item = ClassPool<TowerLayerData>.Get().Update(data.Id);
				if (towerLayers.TryGetValue(data.Tower, out var value))
				{
					value.Add(item);
					continue;
				}
				value = new List<TowerLayerData> { item };
				towerLayers.Add(data.Tower, value);
			}
		}
		openedTowerFloorMax = new Dictionary<int, int>();
		foreach (List<TowerLayerData> value2 in towerLayers.Values)
		{
			if (value2.Count > 0)
			{
				value2.Sort((TowerLayerData a, TowerLayerData b) => a.GetCfgData().Floor.CompareTo(b.GetCfgData().Floor));
				int floor = value2.get_Item(value2.Count - 1).GetCfgData().Floor;
				int tower = value2.get_Item(0).GetCfgData().Tower;
				openedTowerFloorMax.set_Item(tower, floor);
			}
		}
	}

	public void Clear()
	{
		foreach (List<TowerLayerData> value in towerLayers.Values)
		{
			foreach (TowerLayerData item in value)
			{
				ClassPool<TowerLayerData>.Put(item);
			}
		}
		towerLayers.Clear();
		openedTowerFloorMax.Clear();
	}
}
