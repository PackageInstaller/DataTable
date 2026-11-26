using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulEventoption
{
	public int rowOffset;

	public int optionId => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 0);

	public string unlockCondition => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString unlockConditionVStr => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 1);

	public int weight => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 2);

	public int invisibleUnlock => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_eventoption", TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 4));

	public int buttonType => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 5);

	public int option => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 6);

	public string[] optionIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString optionName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_eventoption", TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString optionDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_eventoption", TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 9));

	public int costPoints => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> effect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 11));

	public int nextStep => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 12);

	public int checkType => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 13);

	public int checkDifficulty => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 14);

	public int checklevel => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 15);

	public List<int> effectFail => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetVString(rowOffset, 16));

	public int nextStepFail => TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetInstance().GetInt(rowOffset, 17);

	public static bool operator ==(TDGameEventsCulEventoption left, TDGameEventsCulEventoption right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulEventoption left, TDGameEventsCulEventoption right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulEventoption? left, TDGameEventsCulEventoption? right)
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

	public static bool operator !=(TDGameEventsCulEventoption? left, TDGameEventsCulEventoption? right)
	{
		return !(left == right);
	}
}
