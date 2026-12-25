using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BossChallengeUI
{
	[OriginalName("BossChallengeUI_Default")]
	BossChallengeUI_Default,
	[OriginalName("BossChallengeUI_GreenSnake")]
	BossChallengeUI_GreenSnake,
	[OriginalName("BossChallengeUI_BaoQT")]
	BossChallengeUI_BaoQT,
	[OriginalName("BossChallengeUI_QianNv")]
	BossChallengeUI_QianNv,
	[OriginalName("BossChallengeUI_DunHuang")]
	BossChallengeUI_DunHuang,
	[OriginalName("BossChallengeUI_YunShan")]
	BossChallengeUI_YunShan
}
