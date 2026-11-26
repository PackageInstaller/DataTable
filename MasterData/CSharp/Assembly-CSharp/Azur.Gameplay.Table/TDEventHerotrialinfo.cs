using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEventHerotrialinfo
{
	public int rowOffset;

	public int id => TDBaseTable<TDEventHerotrialinfoTable, TDEventHerotrialinfo, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDEventHerotrialinfoTable, TDEventHerotrialinfo, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> heroParty => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEventHerotrialinfoTable, TDEventHerotrialinfo, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> heroBattle => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEventHerotrialinfoTable, TDEventHerotrialinfo, int>.GetInstance().GetVString(rowOffset, 3));

	public string heroReward => TDBaseTable<TDEventHerotrialinfoTable, TDEventHerotrialinfo, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString heroRewardVStr => TDBaseTable<TDEventHerotrialinfoTable, TDEventHerotrialinfo, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDEventHerotrialinfo left, TDEventHerotrialinfo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEventHerotrialinfo left, TDEventHerotrialinfo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEventHerotrialinfo? left, TDEventHerotrialinfo? right)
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

	public static bool operator !=(TDEventHerotrialinfo? left, TDEventHerotrialinfo? right)
	{
		return !(left == right);
	}
}
