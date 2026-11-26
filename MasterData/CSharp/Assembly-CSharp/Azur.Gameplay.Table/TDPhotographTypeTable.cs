using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotographTypeTable : TDBaseTable<TDPhotographTypeTable, TDPhotographType, int>
{
	protected override string tableName => "photograph_type";

	protected override string fingerprint => "0b8af6fb817a282c4e96939a09616953";

	protected override TDPhotographType OnGenData(TDPhotographType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "typeId", 1 },
			{ "sequence", 2 },
			{ "typeName", 3 }
		};
	}
}
