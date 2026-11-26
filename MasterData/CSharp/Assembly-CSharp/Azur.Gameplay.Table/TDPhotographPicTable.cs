using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotographPicTable : TDBaseTable<TDPhotographPicTable, TDPhotographPic, int>
{
	protected override string tableName => "photograph_pic";

	protected override string fingerprint => "3d745f559f19e1095edbbc783e5509c8";

	protected override TDPhotographPic OnGenData(TDPhotographPic data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "systemUnlock", 1 },
			{ "icon", 2 }
		};
	}
}
