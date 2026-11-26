using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonMaterialDiff
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetInstance().GetInt(rowOffset, 0);

	public int diff => TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetInstance().GetInt(rowOffset, 1);

	public string name => TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString nameVStr => TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDDungeonMaterialDiff left, TDDungeonMaterialDiff right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonMaterialDiff left, TDDungeonMaterialDiff right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonMaterialDiff? left, TDDungeonMaterialDiff? right)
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

	public static bool operator !=(TDDungeonMaterialDiff? left, TDDungeonMaterialDiff? right)
	{
		return !(left == right);
	}
}
