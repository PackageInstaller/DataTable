using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulTrain
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 0);

	public int trainOption => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_train", TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetVString(rowOffset, 3));

	public string amb => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString ambVStr => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetVString(rowOffset, 4);

	public int trainLevel => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 5);

	public int systemId => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 6);

	public int needEXP => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 7);

	public List<List<int>> addTrainAttr => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetVString(rowOffset, 8));

	public int costStamina => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 9);

	public int addEXP => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 10);

	public int addBond => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> addBondkibo => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetVString(rowOffset, 12));

	public int cost => TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetInt(rowOffset, 13);

	public static bool operator ==(TDGameEventsCulTrain left, TDGameEventsCulTrain right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulTrain left, TDGameEventsCulTrain right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulTrain? left, TDGameEventsCulTrain? right)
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

	public static bool operator !=(TDGameEventsCulTrain? left, TDGameEventsCulTrain? right)
	{
		return !(left == right);
	}
}
