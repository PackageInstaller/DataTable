using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDIconographyLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int petid => TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int iconographyLevel => TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetVString(rowOffset, 3);

	public List<int> attrReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetVString(rowOffset, 4));

	public int exp => TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetInt(rowOffset, 5);

	public int surveycoefficient => TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetInt(rowOffset, 6);

	public string[] iconparticulars => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] iconlist => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("iconography_level", TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDIconographyLevel left, TDIconographyLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDIconographyLevel left, TDIconographyLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDIconographyLevel? left, TDIconographyLevel? right)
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

	public static bool operator !=(TDIconographyLevel? left, TDIconographyLevel? right)
	{
		return !(left == right);
	}
}
