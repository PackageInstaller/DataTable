using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeTalent
{
	public int rowOffset;

	public int talentId => TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetInt(rowOffset, 0);

	public int laborCapacityId => TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetInt(rowOffset, 1);

	public int laborTypeId => TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] typeIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] tagIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 5));

	public int talentGroupId => TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetInt(rowOffset, 6);

	public int talentLevel => TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString talentName => Singleton<TableMgr>.Instance.GetLangStr("home_talent", TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString talentNameShort => Singleton<TableMgr>.Instance.GetLangStr("home_talent", TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 9));

	public List<List<int>> buffCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 10));

	public int buffConditionLogic => TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetInt(rowOffset, 11);

	public List<List<int>> buffParams => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> buffId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 13));

	public LangString talentDescription => Singleton<TableMgr>.Instance.GetLangStr("home_talent", TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetInstance().GetVString(rowOffset, 14));

	public static bool operator ==(TDHomeTalent left, TDHomeTalent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeTalent left, TDHomeTalent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeTalent? left, TDHomeTalent? right)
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

	public static bool operator !=(TDHomeTalent? left, TDHomeTalent? right)
	{
		return !(left == right);
	}
}
