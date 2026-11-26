using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSoundBattleTable : TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>
{
	public struct ESoundBattleKey
	{
		public int id;

		public int battleEvent;
	}

	private List<ESoundBattleKey> m_SoundBattleKeys = new List<ESoundBattleKey>();

	protected override string tableName => "sound_battle";

	protected override string fingerprint => "c280555db3864bfcd038110d1c1bdb8c";

	public static TDSoundBattle GetBattleEvent(int battleEvent)
	{
		TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().EnsureDataParsed();
		foreach (ESoundBattleKey soundBattleKey in TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().m_SoundBattleKeys)
		{
			if (soundBattleKey.battleEvent == battleEvent)
			{
				return TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetData(soundBattleKey.id);
			}
		}
		return default;
	}

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDSoundBattle tdData)
	{
		int id = tdData.id;
		int battleEvent = tdData.battleEvent;
		ESoundBattleKey item = new ESoundBattleKey
		{
			id = id,
			battleEvent = battleEvent
		};
		m_SoundBattleKeys.Add(item);
	}

	protected override TDSoundBattle OnGenData(TDSoundBattle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "battleEvent", 1 },
			{ "sfxName", 2 },
			{ "sfxName3P", 3 },
			{ "sfxConfig", 4 }
		};
	}
}
