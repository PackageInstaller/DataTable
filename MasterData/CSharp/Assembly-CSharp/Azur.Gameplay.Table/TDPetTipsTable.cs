using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetTipsTable : TDBaseTable<TDPetTipsTable, TDPetTips, int>
{
	protected override string tableName => "pet_tips";

	protected override string fingerprint => "6748b5f924aecb13cad6666c6204c6c2";

	protected override void ClearExtend()
	{
	}

	protected override TDPetTips OnGenData(TDPetTips data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "tips", 2 }
		};
	}
}
