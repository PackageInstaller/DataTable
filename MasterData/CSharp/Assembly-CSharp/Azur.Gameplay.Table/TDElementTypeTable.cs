using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDElementTypeTable : TDBaseTable<TDElementTypeTable, TDElementType, int>
{
	protected override string tableName => "element_type";

	protected override string fingerprint => "e73c9d56a8fe5113082c6ebc782ca70c";

	protected override void ClearExtend()
	{
	}

	protected override TDElementType OnGenData(TDElementType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "abbrName", 2 },
			{ "elementColor", 3 },
			{ "petPuzzleIcon", 4 },
			{ "petPuzzleColor", 5 },
			{ "petElem", 6 },
			{ "professionColor", 7 },
			{ "elementIcon", 8 },
			{ "teamElementIcon", 9 },
			{ "professionRectangleColor", 10 },
			{ "skillElem", 11 },
			{ "restraint", 12 },
			{ "kiboRestraint", 13 },
			{ "dungeonElementColor", 14 },
			{ "dungeonElementIcon", 15 },
			{ "kiboCardIcon", 16 },
			{ "kiboCardEleBg", 17 },
			{ "kiboBoxCardEleIcon", 18 },
			{ "kiboDuelCard", 19 },
			{ "kiboDuelNameColor", 20 },
			{ "admissioneffects", 21 },
			{ "elementalaltarEffect", 22 },
			{ "elementiconography", 23 },
			{ "elementPetBox", 24 }
		};
	}
}
