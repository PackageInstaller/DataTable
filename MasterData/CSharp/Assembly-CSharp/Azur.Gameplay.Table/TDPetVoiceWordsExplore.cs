using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetVoiceWordsExplore
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetVoiceWordsExploreTable, TDPetVoiceWordsExplore, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_explore", TDBaseTable<TDPetVoiceWordsExploreTable, TDPetVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString puzzleTalk => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_explore", TDBaseTable<TDPetVoiceWordsExploreTable, TDPetVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString puzzleElement => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_explore", TDBaseTable<TDPetVoiceWordsExploreTable, TDPetVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString actionFail => Singleton<TableMgr>.Instance.GetLangStr("pet_voice_words_explore", TDBaseTable<TDPetVoiceWordsExploreTable, TDPetVoiceWordsExplore, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDPetVoiceWordsExplore left, TDPetVoiceWordsExplore right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetVoiceWordsExplore left, TDPetVoiceWordsExplore right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetVoiceWordsExplore? left, TDPetVoiceWordsExplore? right)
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

	public static bool operator !=(TDPetVoiceWordsExplore? left, TDPetVoiceWordsExplore? right)
	{
		return !(left == right);
	}
}
