using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetVoiceWordsSystem
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString captured => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString captureFail => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString greeting => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString upgrade => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString evolve => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString intoTeam => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString intoWheel => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString intoRide => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString touch => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString sleep => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString hungry => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString idle => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_system", TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>.GetInstance().GetVString(rowOffset, 13));

	public static bool operator ==(TDPetVoiceWordsSystem left, TDPetVoiceWordsSystem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetVoiceWordsSystem left, TDPetVoiceWordsSystem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetVoiceWordsSystem? left, TDPetVoiceWordsSystem? right)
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

	public static bool operator !=(TDPetVoiceWordsSystem? left, TDPetVoiceWordsSystem? right)
	{
		return !(left == right);
	}
}
