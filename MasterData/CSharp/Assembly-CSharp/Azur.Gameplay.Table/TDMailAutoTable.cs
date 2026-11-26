using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMailAutoTable : TDBaseTable<TDMailAutoTable, TDMailAuto, int>
{
	protected override string tableName => "mail_auto";

	protected override string fingerprint => "a138ede547253e40c1ff814b184b640e";

	protected override TDMailAuto OnGenData(TDMailAuto data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "mailId", 1 }
		};
	}
}
