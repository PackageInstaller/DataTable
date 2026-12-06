using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class SkillDX79EnableCtrl
{
	private Dictionary<int, SkillDX79_WinPointChangeBuff> _dx79Buffs = new Dictionary<int, SkillDX79_WinPointChangeBuff>();

	private List<GridVector> _dx79Grids = new List<GridVector>();

	private List<int> _dx79GridsIndex = new List<int>();

	public static SkillDX79EnableCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return MapGridLayout.inst.skillDX79EnableCtrl;
		}
	}

	public SkillDX79EnableCtrl()
	{
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.AddEventListener(102, OnUnitsPreEntry, this);
		}
	}

	public void DestroySelf()
	{
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.RemoveEventListener(102, OnUnitsPreEntry, this);
		}
	}

	public void AddDX79Grid(GridVector pos, string param)
	{
		int num = int.Parse(param.Split(';')[1]);
		if (_dx79GridsIndex.Count == 0)
		{
			_dx79GridsIndex.Add(num);
			_dx79Grids.Add(pos);
			return;
		}
		int num2 = _dx79GridsIndex.Count;
		for (int i = 0; i < num2; i++)
		{
			if (_dx79GridsIndex.get_Item(i) > num)
			{
				num2 = i;
				break;
			}
		}
		_dx79GridsIndex.Insert(num2, num);
		_dx79Grids.Insert(num2, pos);
	}

	private void OnUnitsPreEntry(int id, IParam param)
	{
		int count = _dx79Grids.Count;
		if (count <= 1)
		{
			return;
		}
		UnitsPreEnterParam unitsPreEnterParam = param as UnitsPreEnterParam;
		if (!unitsPreEnterParam.isBlock)
		{
			return;
		}
		List<BaseUnitCtrl> units = unitsPreEnterParam.units;
		for (int num = units.Count - 1; num >= 0; num--)
		{
			for (int num2 = count - 1; num2 > 0; num2--)
			{
				if (units.get_Item(num).model.pos == _dx79Grids.get_Item(num2))
				{
					units.RemoveAt(num);
					break;
				}
			}
		}
	}

	public void RecordDXBuff(GridVector pos, SkillDX79_WinPointChangeBuff buff)
	{
		_dx79Buffs.Add(pos.ToInt(), buff);
		if (pos == _dx79Grids.get_Item(0))
		{
			buff.EnableSelf();
		}
	}

	public void EnableNext(GridVector curPos)
	{
		int num = 0;
		for (int i = 0; i < _dx79Grids.Count; i++)
		{
			if (curPos == _dx79Grids.get_Item(i))
			{
				num = i;
				break;
			}
		}
		int num2 = num + 1;
		if (num2 < _dx79Grids.Count)
		{
			GridVector gridVector = _dx79Grids.get_Item(num2);
			_dx79Buffs.get_Item(gridVector.ToInt()).EnableSelf();
		}
	}
}
