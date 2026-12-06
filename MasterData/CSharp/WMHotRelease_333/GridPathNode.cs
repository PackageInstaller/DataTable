using System.Collections.Generic;
using UnityEngine;

public class GridPathNode
{
	public BaseUnitModel unit;

	public GridVector pos;

	public GridPathNode parent;

	public int F;

	public int G;

	public int H;

	public int mobilityCost;

	public List<GridVector> path = new List<GridVector>();

	public GridPathNode(GridVector pos, int mobilityCost = 1)
	{
		this.pos = pos;
		this.mobilityCost = mobilityCost;
	}

	public int ManhattanDistanceTo(GridVector target)
	{
		return Mathf.Abs(pos.x - target.x) + Mathf.Abs(pos.y - target.y);
	}

	public void ReUse(GridVector pos, int mobilityCost, BaseUnitModel unit)
	{
		this.unit = unit;
		this.pos = pos;
		parent = null;
		F = 0;
		G = 0;
		H = 0;
		this.mobilityCost = mobilityCost;
		path.Clear();
	}
}
