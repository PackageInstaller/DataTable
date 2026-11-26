using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDClothingFormulaTable : TDBaseTable<TDClothingFormulaTable, TDClothingFormula, int>
{
	protected override string tableName => "clothing_formula";

	protected override string fingerprint => "ab62f0ce63a2058e87b121afc026c358";

	protected override TDClothingFormula OnGenData(TDClothingFormula data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "icon", 1 },
			{ "color1", 2 },
			{ "color2", 3 },
			{ "color3", 4 },
			{ "color4", 5 }
		};
	}
}
