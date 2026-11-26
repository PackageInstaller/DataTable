using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulTrial
{
	public int rowOffset;

	public int trialId => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> staring => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 2));

	public int difficult => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetInt(rowOffset, 3);

	public int phase => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetInt(rowOffset, 4);

	public string condition => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString conditionVStr => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 5);

	public int ending => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString trialName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_trial", TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] trialPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 8));

	public int rankLevel => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetInt(rowOffset, 9);

	public List<int> skipRank => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> skipScore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 11));

	public int dungeonId => TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetInt(rowOffset, 12);

	public List<List<int>> goal => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 13));

	public List<LangString> goalDes => Singleton<TableMgr>.Instance.GetListLangStr("game_events_cul_trial", TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 14));

	public List<List<int>> effect1 => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> finalscore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 16));

	public List<int> battleEndStory => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 17));

	public List<int> battleStartStory => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 18));

	public List<int> waveEndStory => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().GetVString(rowOffset, 19));

	public static bool operator ==(TDGameEventsCulTrial left, TDGameEventsCulTrial right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulTrial left, TDGameEventsCulTrial right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulTrial? left, TDGameEventsCulTrial? right)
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

	public static bool operator !=(TDGameEventsCulTrial? left, TDGameEventsCulTrial? right)
	{
		return !(left == right);
	}
}
