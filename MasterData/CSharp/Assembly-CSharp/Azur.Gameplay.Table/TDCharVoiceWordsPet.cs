using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharVoiceWordsPet
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString aceReady => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString responseBreak => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString responseLowHP => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString responseSkill => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString passiveSkill => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString puzzleTalk => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString puzzleElement => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString inDanger => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString dying => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString intoBattle => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString responseCharge => Singleton<TableMgr>.Instance.GetLangStr("char_voice_words_pet", TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetInstance().GetVString(rowOffset, 12));

	public static bool operator ==(TDCharVoiceWordsPet left, TDCharVoiceWordsPet right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharVoiceWordsPet left, TDCharVoiceWordsPet right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharVoiceWordsPet? left, TDCharVoiceWordsPet? right)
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

	public static bool operator !=(TDCharVoiceWordsPet? left, TDCharVoiceWordsPet? right)
	{
		return !(left == right);
	}
}
