using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetTrainTipsTable : TDBaseTable<TDPetTrainTipsTable, TDPetTrainTips, int>
{
	protected override string tableName => "pet_train_tips";

	protected override string fingerprint => "db57fe35809bf91540ea2524bbdcc4ad";

	protected override TDPetTrainTips OnGenData(TDPetTrainTips data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "probabilityMin", 1 },
			{ "probabilityMax", 2 },
			{ "probabilityTip", 3 }
		};
	}
}
