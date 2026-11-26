using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTrialPetTable : TDBaseTable<TDTrialPetTable, TDTrialPet, int>
{
	protected override string tableName => "trial_pet";

	protected override string fingerprint => "2a5375a814a304dcf3f112101bfd0449";

	protected override void ClearExtend()
	{
	}

	protected override TDTrialPet OnGenData(TDTrialPet data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "trialPet", 2 },
			{ "trialPetLevel", 3 },
			{ "trialPetDna", 4 },
			{ "trialPethobby", 5 },
			{ "trialPetLearning", 6 }
		};
	}
}
