using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSkillsubAttrupTable : TDBaseTable<TDSkillsubAttrupTable, TDSkillsubAttrup, int>
{
	protected override string tableName => "skillsub_attrup";

	protected override string fingerprint => "499741bcd6a171a12f764ee0a8cee987";

	protected override void ClearExtend()
	{
	}

	protected override TDSkillsubAttrup OnGenData(TDSkillsubAttrup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "attributeList", 1 }
		};
	}
}
