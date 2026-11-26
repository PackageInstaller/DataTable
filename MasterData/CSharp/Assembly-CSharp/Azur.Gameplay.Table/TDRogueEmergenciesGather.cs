using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueEmergenciesGather
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetInt(rowOffset, 0);

	public int gatherid => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetInt(rowOffset, 1);

	public int charactertype => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString charactername => Singleton<TableMgr>.Instance.GetLangStr("rogue_emergencies_gather", TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString speechcontent => Singleton<TableMgr>.Instance.GetLangStr("rogue_emergencies_gather", TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 4));

	public string action => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString actionVStr => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 5);

	public int kiboemotion => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetInt(rowOffset, 6);

	public int isselection => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> jumpconfig => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 8));

	public int nextcontenttype => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetInt(rowOffset, 9);

	public List<List<int>> nextcontentid => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 10));

	public int nextgatherid => TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetInt(rowOffset, 11);

	public List<LangString> jumptext => Singleton<TableMgr>.Instance.GetListLangStr("rogue_emergencies_gather", TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 12));

	public List<List<string>> choiceicon => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetInstance().GetVString(rowOffset, 13));

	public static bool operator ==(TDRogueEmergenciesGather left, TDRogueEmergenciesGather right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueEmergenciesGather left, TDRogueEmergenciesGather right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueEmergenciesGather? left, TDRogueEmergenciesGather? right)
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

	public static bool operator !=(TDRogueEmergenciesGather? left, TDRogueEmergenciesGather? right)
	{
		return !(left == right);
	}
}
