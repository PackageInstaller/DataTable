using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetFeed
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetInt(rowOffset, 0);

	public int intimity => TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetInt(rowOffset, 1);

	public int vigilant => TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> favorite => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> dislike => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> keyPoint => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetVString(rowOffset, 5));

	public int dropId => TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString favoriteAnswer => Singleton<TableMgr>.Instance.GetLangStr("pet_feed", TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString normalAnswer => Singleton<TableMgr>.Instance.GetLangStr("pet_feed", TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString dislikeAnswer => Singleton<TableMgr>.Instance.GetLangStr("pet_feed", TDBaseTable<TDPetFeedTable, TDPetFeed, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDPetFeed left, TDPetFeed right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetFeed left, TDPetFeed right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetFeed? left, TDPetFeed? right)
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

	public static bool operator !=(TDPetFeed? left, TDPetFeed? right)
	{
		return !(left == right);
	}
}
