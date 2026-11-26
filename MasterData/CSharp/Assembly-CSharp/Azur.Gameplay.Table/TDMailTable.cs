using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMailTable : TDBaseTable<TDMailTable, TDMail, int>
{
	protected override string tableName => "mail";

	protected override string fingerprint => "a794363a198b4cffc7d36a8ca785c6f9";

	protected override TDMail OnGenData(TDMail data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "title", 2 },
			{ "name", 3 },
			{ "content", 4 },
			{ "jumpShow", 5 },
			{ "jumpType", 6 },
			{ "link", 7 },
			{ "questionnaireParam", 8 },
			{ "jumpId", 9 },
			{ "iscollection", 10 }
		};
	}
}
