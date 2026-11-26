using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharVoiceTable : TDBaseTable<TDCharVoiceTable, TDCharVoice, int>
{
	protected override string tableName => "char_voice";

	protected override string fingerprint => "7f0c444fb501ade29f9b1913e98b2722";

	protected override TDCharVoice OnGenData(TDCharVoice data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "title", 1 },
			{ "text", 2 },
			{ "audioEvent", 3 },
			{ "action", 4 },
			{ "unlockCondition", 5 },
			{ "unlockConditionText", 6 }
		};
	}
}
