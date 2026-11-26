using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAccessoryRecommend
{
	private Dictionary<int, int> m_recommendDict;

	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 1);

	public int caseId => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString caseName => Singleton<TableMgr>.Instance.GetLangStr("accessory_recommend", TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetVString(rowOffset, 3));

	public int lv => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 4);

	public int recommend1 => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 5);

	public int recommend2 => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 6);

	public int recommend3 => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 7);

	public int recommend4 => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 8);

	public int recommend5 => TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance().GetInt(rowOffset, 9);

	public bool CheckAccessoryRecommend(int accessoryId)
	{
		if (m_recommendDict == null)
		{
			InitRecommendDict();
		}
		if (m_recommendDict != null && m_recommendDict.TryGetValue(accessoryId, out var _))
		{
			return true;
		}
		return false;
	}

	private void InitRecommendDict()
	{
		m_recommendDict = new Dictionary<int, int>();
		m_recommendDict.Add(recommend1, 0);
		m_recommendDict.Add(recommend2, 0);
		m_recommendDict.Add(recommend3, 0);
		m_recommendDict.Add(recommend4, 0);
		m_recommendDict.Add(recommend5, 0);
	}

	public static bool operator ==(TDAccessoryRecommend left, TDAccessoryRecommend right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryRecommend left, TDAccessoryRecommend right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryRecommend? left, TDAccessoryRecommend? right)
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

	public static bool operator !=(TDAccessoryRecommend? left, TDAccessoryRecommend? right)
	{
		return !(left == right);
	}
}
