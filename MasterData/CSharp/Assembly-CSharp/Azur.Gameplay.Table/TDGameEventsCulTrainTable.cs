using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulTrainTable : TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>
{
	protected override string tableName => "game_events_cul_train";

	protected override string fingerprint => "bcdf939ae012be703eef8d1a823493df";

	public TDGameEventsCulTrain GetConfig(int systemID, int trainOption, int trainLevel)
	{
		TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDGameEventsCulTrain> item in TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance())
		{
			TDGameEventsCulTrain value = item.Value;
			if (value.systemId == systemID && value.trainOption == trainOption && value.trainLevel == trainLevel)
			{
				return value;
			}
		}
		return default;
	}

	protected override TDGameEventsCulTrain OnGenData(TDGameEventsCulTrain data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "Id", 0 },
			{ "trainOption", 1 },
			{ "name", 2 },
			{ "icon", 3 },
			{ "amb", 4 },
			{ "trainLevel", 5 },
			{ "systemId", 6 },
			{ "needEXP", 7 },
			{ "addTrainAttr", 8 },
			{ "costStamina", 9 },
			{ "addEXP", 10 },
			{ "addBond", 11 },
			{ "addBondkibo", 12 },
			{ "cost", 13 }
		};
	}
}
