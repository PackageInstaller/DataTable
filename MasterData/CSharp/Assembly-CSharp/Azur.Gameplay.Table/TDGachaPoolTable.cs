using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaPoolTable : TDBaseTable<TDGachaPoolTable, TDGachaPool, int>
{
	protected override string tableName => "gacha_pool";

	protected override string fingerprint => "6a754104dd23494a49870387bad1ab2c";

	protected override TDGachaPool OnGenData(TDGachaPool data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "gachaId", 0 },
			{ "UP_hero_SSR", 1 },
			{ "UP_soulessence_SSR", 2 },
			{ "hero_SSR", 3 },
			{ "soulessence_SSR", 4 },
			{ "UP_hero_SR", 5 },
			{ "UP_soulessence_SR", 6 },
			{ "hero_SR", 7 },
			{ "soulessence_SR", 8 },
			{ "soulessence_R", 9 },
			{ "aim", 10 },
			{ "SR", 11 }
		};
	}
}
