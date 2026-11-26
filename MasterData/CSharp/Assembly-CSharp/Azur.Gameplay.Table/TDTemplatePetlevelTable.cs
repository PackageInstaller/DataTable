using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTemplatePetlevelTable : TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>
{
	protected override string tableName => "template_petlevel";

	protected override string fingerprint => "9e5c7ea012f4dfa3f396aaa6cfdd2e99";

	protected override TDTemplatePetlevel OnGenData(TDTemplatePetlevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "SkillLevel", 1 },
			{ "baseAttribute", 2 },
			{ "extraAttribute", 3 },
			{ "baseElement", 4 },
			{ "basePetDNAList", 5 }
		};
	}
}
