using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetGradeTable : TDBaseTable<TDPetGradeTable, TDPetGrade, int>
{
	protected override string tableName => "pet_grade";

	protected override string fingerprint => "a35caadbf936ebb4f14880fc6cac63d6";

	public TDPetGrade GetByGrade(int grade, int petRank, int petRare)
	{
		TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDPetGrade> item in TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance())
		{
			if (item.Value.petRank == petRank && item.Value.petRare == petRare && item.Value.grade.get_Item(0) <= grade && item.Value.grade.get_Item(1) >= grade)
			{
				return item.Value;
			}
		}
		return default;
	}

	protected override TDPetGrade OnGenData(TDPetGrade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "petRank", 1 },
			{ "petRare", 2 },
			{ "petRareParam", 3 },
			{ "grade", 4 },
			{ "gradeScore", 5 },
			{ "gradeBackground", 6 },
			{ "icon", 7 },
			{ "iconSquare", 8 },
			{ "petPixelBase", 9 },
			{ "petGradeFrame", 10 },
			{ "name", 11 },
			{ "gradeIcon", 12 }
		};
	}
}
