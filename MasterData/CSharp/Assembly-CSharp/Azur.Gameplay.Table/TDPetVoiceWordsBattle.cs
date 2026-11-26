using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetVoiceWordsBattle
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString aceReady => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString responseBreak => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString responseLowHP => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString responseSkill => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString normalAttack_01 => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString normalAttack_02 => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString heavyAttack_01 => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString beHit => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString inDanger => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString starve => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString dying => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString intoBattle => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_battle", TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>.GetInstance().GetVString(rowOffset, 13));

	public static bool operator ==(TDPetVoiceWordsBattle left, TDPetVoiceWordsBattle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetVoiceWordsBattle left, TDPetVoiceWordsBattle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetVoiceWordsBattle? left, TDPetVoiceWordsBattle? right)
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

	public static bool operator !=(TDPetVoiceWordsBattle? left, TDPetVoiceWordsBattle? right)
	{
		return !(left == right);
	}
}
