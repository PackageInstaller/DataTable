using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrustTag
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust_tag", TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetVString(rowOffset, 1));

	public string color => TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString colorVStr => TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetVString(rowOffset, 2);

	public string textColor => TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString textColorVStr => TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetVString(rowOffset, 3);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetVString(rowOffset, 4));

	public int ifFilter => TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetInt(rowOffset, 5);

	public int sort => TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDDungeonEntrustTag left, TDDungeonEntrustTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrustTag left, TDDungeonEntrustTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrustTag? left, TDDungeonEntrustTag? right)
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

	public static bool operator !=(TDDungeonEntrustTag? left, TDDungeonEntrustTag? right)
	{
		return !(left == right);
	}
}
