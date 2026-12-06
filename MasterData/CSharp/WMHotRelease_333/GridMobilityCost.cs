using System.Collections.Generic;

public class GridMobilityCost
{
	public const int DEFAULT_COST = 1;

	private Dictionary<int, GridMobilityCostData> _costData;

	public GridMobilityCost()
	{
		List<MapGridItemData> lstDatas = MapGridLayout.inst.gridData.lstDatas;
		List<GridVector> list = new List<GridVector>();
		for (int i = 0; i < lstDatas.Count; i++)
		{
			list.Add(lstDatas.get_Item(i).pos);
		}
		_costData = new Dictionary<int, GridMobilityCostData>();
		for (int j = 0; j < lstDatas.Count; j++)
		{
			_costData.set_Item(lstDatas.get_Item(j).pos.ToInt(), lstDatas.get_Item(j).gridMobilityCostData);
		}
	}

	public int GetMobilityCost(GridVector pos, ArmySpecify specify, ArmyType armyType)
	{
		int key = pos.ToInt();
		if (_costData.ContainsKey(key))
		{
			return _costData.get_Item(key).GetCost(specify, armyType);
		}
		return 1;
	}
}
