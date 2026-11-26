using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTrainTaskTable : TDBaseTable<TDTrainTaskTable, TDTrainTask, int>
{
	protected override string tableName => "train_task";

	protected override string fingerprint => "29e322d069486f27a81f7a40a7a40d43";

	protected override TDTrainTask OnGenData(TDTrainTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "taskid", 0 },
			{ "dungeonId", 1 },
			{ "taskType", 2 },
			{ "passReward", 3 },
			{ "unlockCondition", 4 },
			{ "taskName", 5 },
			{ "sortId", 6 },
			{ "dec", 7 },
			{ "groupType", 8 },
			{ "showTeamInterim", 9 },
			{ "heroId", 10 },
			{ "UnlockDefault", 11 },
			{ "heroBigPic", 12 },
			{ "heroBigbg", 13 },
			{ "timelimit", 14 },
			{ "heroTittlePic", 15 },
			{ "heroTittleColor", 16 },
			{ "bg", 17 },
			{ "pic1", 18 },
			{ "pic2", 19 },
			{ "pic3", 20 },
			{ "pic2Param", 21 },
			{ "subname", 22 },
			{ "sex", 23 },
			{ "leadgroup", 24 }
		};
	}
}
