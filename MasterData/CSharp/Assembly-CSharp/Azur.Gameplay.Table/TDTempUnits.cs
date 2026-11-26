using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTempUnits
{
	public int rowOffset;

	public int id => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 0);

	public int model_id => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 1);

	public string unit_type => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString unit_typeVStr => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetVString(rowOffset, 2);

	public int max_hp => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 3);

	public float move_speed => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetFloat(rowOffset, 4);

	public float acceleration => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetFloat(rowOffset, 5);

	public float weight => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetFloat(rowOffset, 6);

	public string formation => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString formationVStr => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetVString(rowOffset, 7);

	public int knock_up_chance => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 8);

	public int block_knock_up_chance => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 9);

	public int default_rows => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 10);

	public int default_columns => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 11);

	public float default_cooldown => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetFloat(rowOffset, 12);

	public int skill_id => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 13);

	public int vision => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 14);

	public int weapon_id => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 15);

	public int groups => TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetInt(rowOffset, 16);

	public Dictionary<string, int> status => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDTempUnitsTable, TDTempUnits, int>.GetInstance().GetVString(rowOffset, 17));

	public static bool operator ==(TDTempUnits left, TDTempUnits right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTempUnits left, TDTempUnits right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTempUnits? left, TDTempUnits? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDTempUnits? left, TDTempUnits? right)
	{
		return !(left == right);
	}
}
