using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulAssistlevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int assisId => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int bondLevel => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int needPoints => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> effect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_assistlevel", TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString unlockdesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_assistlevel", TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString traindesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_assistlevel", TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 8));

	public int assistoriginid => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 9);

	public bool isflash => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetBool(rowOffset, 10);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_assistlevel", TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 11));

	public int storyId => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> lvlupeffect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 13));

	public List<List<int>> assistTrainWeight => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 14));

	public int assistTrainModifier => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 15);

	public int bondTrainProbability => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 16);

	public int bondTrainModifier => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 17);

	public List<int> assistTrainAdd => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetVString(rowOffset, 18));

	public int assistmoodModifieradd => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 19);

	public int assistStaminacost => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 20);

	public int finalscore => TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetInt(rowOffset, 21);

	public static bool operator ==(TDGameEventsCulAssistlevel left, TDGameEventsCulAssistlevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulAssistlevel left, TDGameEventsCulAssistlevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulAssistlevel? left, TDGameEventsCulAssistlevel? right)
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

	public static bool operator !=(TDGameEventsCulAssistlevel? left, TDGameEventsCulAssistlevel? right)
	{
		return !(left == right);
	}
}
