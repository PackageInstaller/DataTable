using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulTrialWaveTable : TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>
{
	private Dictionary<(int trialId, int waveId), TDGameEventsCulTrialWave> trialWaveConfig;

	private Dictionary<int, List<TDGameEventsCulTrialWave>> trialWaveListConfig;

	protected override string tableName => "game_events_cul_trial_wave";

	protected override string fingerprint => "f05fab9aa65b8906e6be2af85cfe8a16";

	public TDGameEventsCulTrialWave GetConfig(int trialId, int waveId)
	{
		if (trialWaveConfig == null)
		{
			TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().EnsureDataParsed();
			trialWaveConfig = new Dictionary<(int, int), TDGameEventsCulTrialWave>(TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().count);
			using TableEnumerator tableEnumerator = GetEnumerator();
			while (tableEnumerator.MoveNext())
			{
				KeyValuePair<int, TDGameEventsCulTrialWave> current = tableEnumerator.Current;
				trialWaveConfig.set_Item((current.Value.trialId, current.Value.waveId), current.Value);
			}
		}
		trialWaveConfig.TryGetValue((trialId, waveId), out var value);
		return value;
	}

	public List<TDGameEventsCulTrialWave> GetWavesByTrialId(int trialId)
	{
		if (trialWaveListConfig == null)
		{
			TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().EnsureDataParsed();
			trialWaveListConfig = new Dictionary<int, List<TDGameEventsCulTrialWave>>();
			using TableEnumerator tableEnumerator = GetEnumerator();
			while (tableEnumerator.MoveNext())
			{
				TDGameEventsCulTrialWave value = tableEnumerator.Current.Value;
				if (!trialWaveListConfig.TryGetValue(value.trialId, out var value2))
				{
					value2 = new List<TDGameEventsCulTrialWave>();
					trialWaveListConfig.set_Item(value.trialId, value2);
				}
				value2.Add(value);
			}
		}
		trialWaveListConfig.TryGetValue(trialId, out var value3);
		return value3;
	}

	protected override TDGameEventsCulTrialWave OnGenData(TDGameEventsCulTrialWave data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "Id", 0 },
			{ "trialId", 1 },
			{ "waveId", 2 },
			{ "worldMapId", 3 },
			{ "commonScore", 4 },
			{ "eliteScore", 5 },
			{ "eliteHpCoefficient", 6 },
			{ "bossScore", 7 },
			{ "bossHpCoefficient", 8 },
			{ "waveScore", 9 }
		};
	}
}
