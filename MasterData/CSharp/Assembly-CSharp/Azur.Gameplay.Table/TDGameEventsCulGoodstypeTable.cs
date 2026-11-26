using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulGoodstypeTable : TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>
{
	protected override string tableName => "game_events_cul_goodstype";

	protected override string fingerprint => "b63d9ca552db3bbb47ec0769ee64c79f";

	protected override TDGameEventsCulGoodstype OnGenData(TDGameEventsCulGoodstype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "systemId", 2 },
			{ "clienttype", 3 },
			{ "limitbyday", 4 },
			{ "limitbyall", 5 },
			{ "limitbydaytips", 6 },
			{ "limitbyalltips", 7 },
			{ "limitshoptips", 8 }
		};
	}
}
