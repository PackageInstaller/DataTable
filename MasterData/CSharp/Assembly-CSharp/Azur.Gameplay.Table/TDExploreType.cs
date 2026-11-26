using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDExploreType
{
	public int rowOffset;

	public int id => TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString introducetext => Singleton<TableMgr>.Instance.GetLangStr("explore_type", TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetInstance().GetVString(rowOffset, 1));

	public string exploreimage => TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString exploreimageVStr => TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetInstance().GetVString(rowOffset, 2);

	public LangString desctext => Singleton<TableMgr>.Instance.GetLangStr("explore_type", TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetInstance().GetVString(rowOffset, 3));

	public string exploreIcon => TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString exploreIconVStr => TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDExploreType left, TDExploreType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExploreType left, TDExploreType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExploreType? left, TDExploreType? right)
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

	public static bool operator !=(TDExploreType? left, TDExploreType? right)
	{
		return !(left == right);
	}
}
