using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharVoiceWordsSystem
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString enterInterface_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString enterInterface_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString enterInterface_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString introduce => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString aboutSelf_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString aboutSelf_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString aboutPlayer_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString aboutPlayer_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString aboutPet_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString aboutPet_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString aboutWorld_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString aboutWorld_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 13));

	public LangString information => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 14));

	public LangString forming => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 15));

	public LangString obtain => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 16));

	public LangString shown => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 17));

	public LangString materialChoose => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 18));

	public LangString levelBreak => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 19));

	public LangString sameUnitBreak => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 20));

	public LangString talent => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 21));

	public LangString changeKibo => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 22));

	public LangString changeEquip => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 23));

	public LangString changeClothing => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 24));

	public LangString changeWeapon => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 25));

	public LangString idleGift => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 26));

	public LangString presentFavorite => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 27));

	public LangString presentNormal => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 28));

	public LangString checkIn => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 29));

	public LangString relationship_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 30));

	public LangString relationship_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 31));

	public LangString relationship_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 32));

	public LangString relationship_04 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 33));

	public LangString relationship_05 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 34));

	public LangString wishFurniture => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 35));

	public LangString birthday => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 36));

	public LangString birthdayThoughts => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 37));

	public LangString fishingThrow => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 38));

	public LangString fishingHold_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 39));

	public LangString fishingHold_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 40));

	public LangString fishingHold_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 41));

	public LangString fishingHold_04 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 42));

	public LangString fishingWin => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 43));

	public LangString fishingFail => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 44));

	public LangString idle1 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 45));

	public LangString idle2 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 46));

	public LangString idleFavorAbility_01 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 47));

	public LangString idleFavorAbility_02 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 48));

	public LangString idleFavorAbility_03 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 49));

	public LangString idleFavorAbility_04 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 50));

	public LangString idleFavorAbility_05 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 51));

	public LangString idle3 => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_system", TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 52));

	public static bool operator ==(TDCharVoiceWordsSystem left, TDCharVoiceWordsSystem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharVoiceWordsSystem left, TDCharVoiceWordsSystem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharVoiceWordsSystem? left, TDCharVoiceWordsSystem? right)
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

	public static bool operator !=(TDCharVoiceWordsSystem? left, TDCharVoiceWordsSystem? right)
	{
		return !(left == right);
	}
}
