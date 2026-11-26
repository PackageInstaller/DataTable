using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldEffect
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldEffectTable, TDWorldEffect, int>.GetInstance().GetInt(rowOffset, 0);

	public int effectType => TDBaseTable<TDWorldEffectTable, TDWorldEffect, int>.GetInstance().GetInt(rowOffset, 1);

	public string[] effectPrefab => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldEffectTable, TDWorldEffect, int>.GetInstance().GetVString(rowOffset, 2));

	public int effectLength => TDBaseTable<TDWorldEffectTable, TDWorldEffect, int>.GetInstance().GetInt(rowOffset, 3);

	public int reboundCount => TDBaseTable<TDWorldEffectTable, TDWorldEffect, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] vfxPrefab => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldEffectTable, TDWorldEffect, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDWorldEffect left, TDWorldEffect right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEffect left, TDWorldEffect right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEffect? left, TDWorldEffect? right)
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

	public static bool operator !=(TDWorldEffect? left, TDWorldEffect? right)
	{
		return !(left == right);
	}
}
