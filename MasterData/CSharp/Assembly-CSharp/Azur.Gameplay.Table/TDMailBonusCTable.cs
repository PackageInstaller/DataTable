using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMailBonusCTable : TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>
{
	protected override string tableName => "mail_bonus_c";

	protected override string fingerprint => "b2b4fb167e5a98a9ed5ff6581600a3a8";

	protected override TDMailBonusC OnGenData(TDMailBonusC data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "words", 1 }
		};
	}
}
