using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRobotTable : TDBaseTable<TDRobotTable, TDRobot, int>
{
	protected override string tableName => "robot";

	protected override string fingerprint => "1eec34193bab5918ba188b0270f06bfd";

	protected override TDRobot OnGenData(TDRobot data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "lv", 2 },
			{ "combat", 3 },
			{ "robotlv", 4 },
			{ "heroid", 5 },
			{ "stageid", 6 }
		};
	}
}
