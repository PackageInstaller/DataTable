using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharVoiceWordsBattleTable : TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>
{
	protected override string tableName => "char_voice_words_battle";

	protected override string fingerprint => "521610490b0a5205f1569dc25450c588";

	protected override TDCharVoiceWordsBattle OnGenData(TDCharVoiceWordsBattle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(67)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "Dodge", 2 },
			{ "QiboCapture", 3 },
			{ "NormalSkill", 4 },
			{ "UltimateSkillFace", 5 },
			{ "UltimateSkillAttack", 6 },
			{ "UltimateSkillEnd", 7 },
			{ "AttackLight_001", 8 },
			{ "AttackLight_002", 9 },
			{ "AttackLight_003", 10 },
			{ "AttackMedium_001", 11 },
			{ "AttackMedium_002", 12 },
			{ "AttackMedium_003", 13 },
			{ "AttackHeavy_001", 14 },
			{ "AttackHeavy_002", 15 },
			{ "AttackHeavy_003", 16 },
			{ "HPLow", 17 },
			{ "BeHit_001", 18 },
			{ "BeHit_002", 19 },
			{ "BeHitStrong_001", 20 },
			{ "BeHitStrong_002", 21 },
			{ "Down", 22 },
			{ "Healed", 23 },
			{ "OverDrive", 24 },
			{ "DischargeAble", 25 },
			{ "Discharge", 26 },
			{ "EnemyBreak", 27 },
			{ "BreakCheer", 28 },
			{ "EliteDefeated", 29 },
			{ "Change", 30 },
			{ "Support", 31 },
			{ "BattleStart_01", 32 },
			{ "BattleStart_02", 33 },
			{ "BattleStart_03", 34 },
			{ "Abnormal_01", 35 },
			{ "Abnormal_02", 36 },
			{ "Abnormal_03", 37 },
			{ "Combo200", 38 },
			{ "Combo500", 39 },
			{ "Combo900", 40 },
			{ "PetUltimateRelease", 41 },
			{ "PetUltimateHint", 42 },
			{ "Counter", 43 },
			{ "KinsAttack", 44 },
			{ "UltimateSkillCheer", 45 },
			{ "BattleVictory", 46 },
			{ "SupportFR", 47 },
			{ "SwitchFR", 48 },
			{ "BossEnter", 49 },
			{ "BossShown", 50 },
			{ "BossStage_01", 51 },
			{ "BossStage_02", 52 },
			{ "BossStage_03", 53 },
			{ "BossWeak_01", 54 },
			{ "BossWeak_02", 55 },
			{ "BossDoneHit", 56 },
			{ "BossUltimateSkill", 57 },
			{ "BossInvincible", 58 },
			{ "BossSummon", 59 },
			{ "BossTransform", 60 },
			{ "BossKilled", 61 },
			{ "SummonBattle", 62 },
			{ "ProprietaryKiboSkill", 63 },
			{ "StarlinkSuccess", 64 },
			{ "StarlinkFail_01", 65 },
			{ "StarlinkFail_02", 66 }
		};
	}
}
