using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ScoreType
{
	[OriginalName("ScoreType_Unknow")]
	ScoreType_Unknow,
	[OriginalName("ScoreType_Arena")]
	ScoreType_Arena,
	[OriginalName("ScoreType_BossChallenge")]
	ScoreType_BossChallenge,
	[OriginalName("ScoreType_MusicGame")]
	ScoreType_MusicGame,
	[OriginalName("ScoreType_MakeMoney")]
	ScoreType_MakeMoney,
	[OriginalName("ScoreType_WordsAuspicious")]
	ScoreType_WordsAuspicious,
	[OriginalName("ScoreType_YunShanRefineDemon")]
	ScoreType_YunShanRefineDemon
}
