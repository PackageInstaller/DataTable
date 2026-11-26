using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTemplateHerolevelTable : TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>
{
	protected override string tableName => "template_herolevel";

	protected override string fingerprint => "fcd2d166258754a7cb0403704751df27";

	protected override TDTemplateHerolevel OnGenData(TDTemplateHerolevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "SkillLevel", 1 },
			{ "baseAttribute", 2 },
			{ "extraAttribute", 3 },
			{ "baseElement", 4 },
			{ "baseWeaponSkillList", 5 },
			{ "baseEquipSkillList", 6 }
		};
	}
}
