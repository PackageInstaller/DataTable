using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAccessoryMain
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetInt(rowOffset, 1);

	public int mainAttrId => TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetInt(rowOffset, 2);

	public int attrType => TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetInt(rowOffset, 3);

	public int level => TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> battleInfo => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString battleInfoName => Singleton<TableMgr>.Instance.GetLangStr("accessory_main", TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetVString(rowOffset, 6));

	public int value => TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetInt(rowOffset, 7);

	public int patternId => TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDAccessoryMain left, TDAccessoryMain right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryMain left, TDAccessoryMain right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryMain? left, TDAccessoryMain? right)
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

	public static bool operator !=(TDAccessoryMain? left, TDAccessoryMain? right)
	{
		return !(left == right);
	}
}
