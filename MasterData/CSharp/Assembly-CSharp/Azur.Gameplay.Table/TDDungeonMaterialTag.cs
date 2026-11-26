using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonMaterialTag
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_material_tag", TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> unlock => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> showCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance().GetVString(rowOffset, 3));

	public int sort => TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] bg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDDungeonMaterialTag left, TDDungeonMaterialTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonMaterialTag left, TDDungeonMaterialTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonMaterialTag? left, TDDungeonMaterialTag? right)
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

	public static bool operator !=(TDDungeonMaterialTag? left, TDDungeonMaterialTag? right)
	{
		return !(left == right);
	}
}
