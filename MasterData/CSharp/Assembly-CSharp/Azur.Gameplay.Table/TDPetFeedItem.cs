using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetFeedItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>.GetInstance().GetVString(rowOffset, 2));

	public int dnaParam => TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>.GetInstance().GetInt(rowOffset, 3);

	public int homedropId => TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>.GetInstance().GetInt(rowOffset, 4);

	public bool isReuse => TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>.GetInstance().GetBool(rowOffset, 5);

	public string[] bg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDPetFeedItem left, TDPetFeedItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetFeedItem left, TDPetFeedItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetFeedItem? left, TDPetFeedItem? right)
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

	public static bool operator !=(TDPetFeedItem? left, TDPetFeedItem? right)
	{
		return !(left == right);
	}
}
