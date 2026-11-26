using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDUnitProperty
{
	public int rowOffset;

	public int id => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetInt(rowOffset, 0);

	public int baseAttributeId => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetInt(rowOffset, 1);

	public int behavior => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetInt(rowOffset, 2);

	public float confrontDistance => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetFloat(rowOffset, 3);

	public float avoidnessHeatLevel => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetFloat(rowOffset, 4);

	public float avoidnessHeatDecayRate => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetFloat(rowOffset, 5);

	public float flashRate => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetFloat(rowOffset, 6);

	public int followId => TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetInt(rowOffset, 7);

	public Dictionary<string, float> paramFloat => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetVString(rowOffset, 8));

	public Dictionary<string, string> paramStr => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetVString(rowOffset, 9));

	public Dictionary<string, int> paramInt => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetVString(rowOffset, 10));

	public Dictionary<string, bool> paramBool => Singleton<TableMgr>.Instance.GetStrBoolDict(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDUnitProperty left, TDUnitProperty right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUnitProperty left, TDUnitProperty right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUnitProperty? left, TDUnitProperty? right)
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

	public static bool operator !=(TDUnitProperty? left, TDUnitProperty? right)
	{
		return !(left == right);
	}
}
