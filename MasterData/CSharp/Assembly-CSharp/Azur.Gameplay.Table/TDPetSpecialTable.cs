using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDPetSpecialTable : TDBaseTable<TDPetSpecialTable, TDPetSpecial, VString>
{
	protected override string tableName => "pet_special";

	protected override string fingerprint => "b71ea72e74eddf1c4c2105343df67d03";

	protected override TDPetSpecial OnGenData(TDPetSpecial data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "specialParam", 2 },
			{ "areaId", 3 },
			{ "element", 4 },
			{ "mail", 5 }
		};
	}
}
