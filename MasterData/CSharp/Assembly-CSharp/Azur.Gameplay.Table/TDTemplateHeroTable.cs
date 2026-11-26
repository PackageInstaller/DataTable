using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTemplateHeroTable : TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>
{
	protected override string tableName => "template_hero";

	protected override string fingerprint => "2e5a15833c335c78f3bb9abc54daf3a0";

	protected override void ClearExtend()
	{
	}

	protected override TDTemplateHero OnGenData(TDTemplateHero data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "level", 2 },
			{ "baseAttribute", 3 },
			{ "ascension", 4 }
		};
	}
}
