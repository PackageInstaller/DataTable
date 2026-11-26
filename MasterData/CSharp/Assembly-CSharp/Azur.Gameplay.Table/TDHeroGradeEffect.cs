using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHeroGradeEffect
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> gradeSkill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<int, int> switchSkill => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDHeroGradeEffect left, TDHeroGradeEffect right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroGradeEffect left, TDHeroGradeEffect right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroGradeEffect? left, TDHeroGradeEffect? right)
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

	public static bool operator !=(TDHeroGradeEffect? left, TDHeroGradeEffect? right)
	{
		return !(left == right);
	}
}
