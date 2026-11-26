using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsKiboSurvey
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_survey", TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_survey", TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> kiboMission => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetVString(rowOffset, 4));

	public string kiboPicParam => TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString kiboPicParamVStr => TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetVString(rowOffset, 5);

	public List<int> rewardid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetVString(rowOffset, 6));

	public int unlockTime => TDBaseTable<TDGameEventsKiboSurveyTable, TDGameEventsKiboSurvey, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDGameEventsKiboSurvey left, TDGameEventsKiboSurvey right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsKiboSurvey left, TDGameEventsKiboSurvey right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsKiboSurvey? left, TDGameEventsKiboSurvey? right)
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

	public static bool operator !=(TDGameEventsKiboSurvey? left, TDGameEventsKiboSurvey? right)
	{
		return !(left == right);
	}
}
