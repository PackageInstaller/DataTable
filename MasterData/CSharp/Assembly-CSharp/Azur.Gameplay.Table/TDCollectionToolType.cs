using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCollectionToolType
{
	public int rowOffset;

	public int type => TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("collection_tool_type", TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] typeIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> typegroup => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetInstance().GetVString(rowOffset, 4));

	public int action => TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDCollectionToolType left, TDCollectionToolType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCollectionToolType left, TDCollectionToolType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCollectionToolType? left, TDCollectionToolType? right)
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

	public static bool operator !=(TDCollectionToolType? left, TDCollectionToolType? right)
	{
		return !(left == right);
	}
}
