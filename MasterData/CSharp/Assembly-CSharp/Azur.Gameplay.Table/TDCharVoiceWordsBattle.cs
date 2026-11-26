using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharVoiceWordsBattle
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString dodge => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString qiboCapture => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString normalSkill => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString ultimateSkillFace => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString ultimateSkillAttack => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString ultimateSkillEnd => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString attackLight_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString attackLight_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString attackLight_003 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString attackMedium_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString attackMedium_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString attackMedium_003 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 13));

	public LangString attackHeavy_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 14));

	public LangString attackHeavy_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 15));

	public LangString attackHeavy_003 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 16));

	public LangString hPLow => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 17));

	public LangString beHit_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 18));

	public LangString beHit_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 19));

	public LangString beHitStrong_001 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 20));

	public LangString beHitStrong_002 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 21));

	public LangString down => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 22));

	public LangString healed => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 23));

	public LangString overDrive => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 24));

	public LangString dischargeAble => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 25));

	public LangString discharge => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 26));

	public LangString enemyBreak => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 27));

	public LangString breakCheer => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 28));

	public LangString eliteDefeated => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 29));

	public LangString change => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 30));

	public LangString support => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 31));

	public LangString battleStart_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 32));

	public LangString battleStart_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 33));

	public LangString battleStart_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 34));

	public LangString abnormal_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 35));

	public LangString abnormal_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 36));

	public LangString abnormal_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 37));

	public LangString combo200 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 38));

	public LangString combo500 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 39));

	public LangString combo900 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 40));

	public LangString petUltimateRelease => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 41));

	public LangString petUltimateHint => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 42));

	public LangString counter => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 43));

	public LangString kinsAttack => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 44));

	public LangString ultimateSkillCheer => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 45));

	public LangString battleVictory => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 46));

	public LangString supportFR => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 47));

	public LangString switchFR => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 48));

	public LangString bossEnter => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 49));

	public LangString bossShown => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 50));

	public LangString bossStage_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 51));

	public LangString bossStage_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 52));

	public LangString bossStage_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 53));

	public LangString bossWeak_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 54));

	public LangString bossWeak_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 55));

	public LangString bossDoneHit => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 56));

	public LangString bossUltimateSkill => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 57));

	public LangString bossInvincible => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 58));

	public LangString bossSummon => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 59));

	public LangString bossTransform => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 60));

	public LangString bossKilled => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 61));

	public LangString summonBattle => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 62));

	public LangString proprietaryKiboSkill => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 63));

	public LangString starlinkSuccess => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 64));

	public LangString starlinkFail_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 65));

	public LangString starlinkFail_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_battle", TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 66));

	public static bool operator ==(TDCharVoiceWordsBattle left, TDCharVoiceWordsBattle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharVoiceWordsBattle left, TDCharVoiceWordsBattle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharVoiceWordsBattle? left, TDCharVoiceWordsBattle? right)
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

	public static bool operator !=(TDCharVoiceWordsBattle? left, TDCharVoiceWordsBattle? right)
	{
		return !(left == right);
	}
}
