using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeTechnologyTree
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_technology_tree", TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] markIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetVString(rowOffset, 3));

	public int category => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 4);

	public int nodeType => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 5);

	public int locationX => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 6);

	public int locationY => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> pretechnologyTypeId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> posttechnologyTypeId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetVString(rowOffset, 9));

	public int nodeTypeIcon => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> pretechnologyToIndex => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> posttechnologyFromIndex => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetVString(rowOffset, 12));

	public int isRecommend => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 13);

	public int isAutoUnlock => TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance().GetInt(rowOffset, 14);

	public static bool operator ==(TDHomeTechnologyTree left, TDHomeTechnologyTree right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeTechnologyTree left, TDHomeTechnologyTree right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeTechnologyTree? left, TDHomeTechnologyTree? right)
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

	public static bool operator !=(TDHomeTechnologyTree? left, TDHomeTechnologyTree? right)
	{
		return !(left == right);
	}
}
