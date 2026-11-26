using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFrameTextureTable : TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>
{
	protected override string tableName => "frame_texture";

	protected override string fingerprint => "a60e01f219883399586b2ca6bc2ee660";

	protected override TDFrameTexture OnGenData(TDFrameTexture data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "frameImage", 1 },
			{ "column", 2 },
			{ "row", 3 },
			{ "frameNum", 4 },
			{ "fps", 5 }
		};
	}
}
