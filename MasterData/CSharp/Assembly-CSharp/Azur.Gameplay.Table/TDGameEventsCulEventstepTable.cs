using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulEventstepTable : TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>
{
	private Dictionary<(int eventID, int stepID), TDGameEventsCulEventstep> eventStepConfig;

	protected override string tableName => "game_events_cul_eventstep";

	protected override string fingerprint => "f341affe76eaf7dc78f2c486e0a92d58";

	public TDGameEventsCulEventstep GetConfig(int eventID, int stepID)
	{
		if (eventStepConfig == null)
		{
			TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().EnsureDataParsed();
			eventStepConfig = new Dictionary<(int, int), TDGameEventsCulEventstep>(TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().count);
			using TableEnumerator tableEnumerator = GetEnumerator();
			while (tableEnumerator.MoveNext())
			{
				KeyValuePair<int, TDGameEventsCulEventstep> current = tableEnumerator.Current;
				eventStepConfig.set_Item((current.Value.systemId, current.Value.step), current.Value);
			}
		}
		eventStepConfig.TryGetValue((eventID, stepID), out var value);
		return value;
	}

	protected override TDGameEventsCulEventstep OnGenData(TDGameEventsCulEventstep data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "systemId", 1 },
			{ "step", 2 },
			{ "nextStep", 3 },
			{ "isFirstStep", 4 },
			{ "character", 5 },
			{ "text", 6 },
			{ "option", 7 }
		};
	}
}
