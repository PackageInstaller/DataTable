using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDElementFormulaTable : TDBaseTable<TDElementFormulaTable, TDElementFormula, int>
{
	protected override string tableName => "element_formula";

	protected override string fingerprint => "133a18468bef58a9888835b0462b5f05";

	protected override void ClearExtend()
	{
	}

	protected override TDElementFormula OnGenData(TDElementFormula data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "functionOutput", 1 }
		};
	}
}
