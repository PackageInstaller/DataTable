using System.Collections.Generic;

public class GridPathNodeCache
{
	private List<GridPathNode> _gridsCache = new List<GridPathNode>();

	private int _gridsIndex;

	public GridPathNode GetNode(GridVector grid, int mobilityCost, BaseUnitModel unit)
	{
		while (_gridsIndex >= _gridsCache.Count)
		{
			_gridsCache.Add(new GridPathNode(grid, mobilityCost));
		}
		GridPathNode gridPathNode = _gridsCache.get_Item(_gridsIndex);
		gridPathNode.ReUse(grid, mobilityCost, unit);
		_gridsIndex++;
		return gridPathNode;
	}

	public void ResetCache()
	{
		_gridsIndex = 0;
	}
}
