using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharVoiceWordsExplore
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString idle => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString idleFavorAbility => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString greetingMorning => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString greetingAfternoon => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString greetingEvening => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString idleWeather_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString idleWeather_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString treasureFound_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString treasureFound_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString treasureGet_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString treasureGet_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString treasureGet_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 13));

	public LangString resourceFound_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 14));

	public LangString resourceFound_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 15));

	public LangString resourceGet_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 16));

	public LangString resourceGet_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 17));

	public LangString resourceGet_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 18));

	public LangString worldPuzzleSolve => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 19));

	public LangString normalPuzzleSolve => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 20));

	public LangString itemRequired_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 21));

	public LangString itemRequired_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 22));

	public LangString switchChara => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 23));

	public LangString scenery => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 24));

	public LangString landMark => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 25));

	public LangString normalEnemy => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 26));

	public LangString strongEnemy => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 27));

	public LangString foundbyEnemy => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 28));

	public LangString escapefromEnemy => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 29));

	public LangString backHPHigh => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 30));

	public LangString backHPMed => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 31));

	public LangString backHPLow => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 32));

	public LangString backFailed => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 33));

	public LangString victoryMVP => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 34));

	public LangString victoryAudience => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 35));

	public LangString victory => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 36));

	public LangString healWarning => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 37));

	public LangString questTake => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 38));

	public LangString questComplete_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 39));

	public LangString questComplete_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 40));

	public LangString dash_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 41));

	public LangString dash_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 42));

	public LangString dash_003 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 43));

	public LangString jump_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 44));

	public LangString jump_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 45));

	public LangString jump_003 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 46));

	public LangString leap_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 47));

	public LangString leap_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 48));

	public LangString mountRide => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 49));

	public LangString mountFly => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 50));

	public LangString mountSwim => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 51));

	public LangString mountDive => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 52));

	public LangString summonPuzzle => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 53));

	public LangString summonBattle => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 54));

	public LangString enterMap => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 55));

	public LangString enterBirthPlace => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 56));

	public LangString enterSP => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 57));

	public LangString unLockTeleport => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 58));

	public LangString unLockTower => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 59));

	public LangString qiboCapture => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 60));

	public LangString dropStep_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 61));

	public LangString dropStep_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 62));

	public LangString dropStep_003 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 63));

	public LangString wallKickJump_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 64));

	public LangString wallKickJump_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 65));

	public LangString wallKickJump_003 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_explore", TDBaseTable<TDCharVoiceWordsExploreTable, TDCharVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 66));

	public static bool operator ==(TDCharVoiceWordsExplore left, TDCharVoiceWordsExplore right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharVoiceWordsExplore left, TDCharVoiceWordsExplore right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharVoiceWordsExplore? left, TDCharVoiceWordsExplore? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDCharVoiceWordsExplore? left, TDCharVoiceWordsExplore? right)
	{
		return !(left == right);
	}
}
