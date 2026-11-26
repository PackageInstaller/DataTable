using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDSkillsubEleValue
{
	public int rowOffset;

	public int id => TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().GetInt(rowOffset, 0);

	public int elementId => TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().GetInt(rowOffset, 1);

	public int skillId => TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().GetInt(rowOffset, 2);

	public int level => TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().GetInt(rowOffset, 3);

	public Dictionary<int, int> valueParam => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().GetVString(rowOffset, 4));

	public int overrideDuration => TDBaseTable<TDSkillsubEleValueTable, TDSkillsubEleValue, int>.GetInstance().GetInt(rowOffset, 5);

	public Dictionary<int, int> GetValueParam()
	{
		return valueParam;
	}

	public static bool operator ==(TDSkillsubEleValue left, TDSkillsubEleValue right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillsubEleValue left, TDSkillsubEleValue right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillsubEleValue? left, TDSkillsubEleValue? right)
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

	public static bool operator !=(TDSkillsubEleValue? left, TDSkillsubEleValue? right)
	{
		return !(left == right);
	}
}
