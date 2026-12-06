using System.Collections.Generic;

public class SkillIndicatorData
{
	private BaseUnitCtrl _unit;

	private IndicatorDir _dir;

	private List<GridVector> _originRedPos = new List<GridVector>();

	private List<GridVector> _pos = new List<GridVector>();

	private Dictionary<GridFilterType, List<string>> _rangeGridsFilter;

	public MapGridType indicatorType;

	public SkillIndicatorData(List<GridVector> redPos, GridVector casterPos, BaseUnitCtrl unit, MapGridType gridType, Dictionary<GridFilterType, List<string>> rangeGridsFilter)
	{
		_originRedPos = redPos;
		_unit = unit;
		_dir = unit.model.curIndicatorDir;
		indicatorType = gridType;
		_rangeGridsFilter = rangeGridsFilter;
	}

	public List<GridVector> GetRedPos(GridVector centerPos)
	{
		if (_originRedPos == null)
		{
			return null;
		}
		if (centerPos == null)
		{
			centerPos = _unit.model.pos;
		}
		RefreshPosByDir(_originRedPos, _pos, centerPos);
		return _pos;
	}

	private void RefreshPosByDir(List<GridVector> originPos, List<GridVector> newPos, GridVector centerPos)
	{
		newPos.Clear();
		bool flag = _dir != IndicatorDir.Right;
		for (int i = 0; i < originPos.Count; i++)
		{
			GridVector gridVector = originPos.get_Item(i);
			if (flag)
			{
				gridVector = GridVectorHelper.RotateByDir(originPos.get_Item(i), centerPos, _dir);
			}
			if (MapGridItemCtrl.CheckIsAttackablePos(gridVector) && CheckUsePos(gridVector, _rangeGridsFilter))
			{
				newPos.Add(gridVector);
			}
		}
	}

	private bool CheckUsePos(GridVector pos, Dictionary<GridFilterType, List<string>> rangeGridsFilter)
	{
		if (rangeGridsFilter.Count > 0)
		{
			bool flag = true;
			if (rangeGridsFilter.TryGetValue(GridFilterType.HadUnit, out var value))
			{
				flag = value.get_Item(0) != "0";
			}
			rangeGridsFilter.TryGetValue(GridFilterType.DXType, out var value2);
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(pos);
			if (!flag && byPos.hasUnit)
			{
				return false;
			}
			bool flag2 = false;
			if (value2 != null)
			{
				for (int i = 0; i < value2.Count; i++)
				{
					string item = value2.get_Item(i);
					if (byPos.data.effects.Contains(item))
					{
						flag2 = true;
						break;
					}
				}
			}
			else
			{
				flag2 = true;
			}
			if (!flag2)
			{
				return false;
			}
		}
		return true;
	}
}
