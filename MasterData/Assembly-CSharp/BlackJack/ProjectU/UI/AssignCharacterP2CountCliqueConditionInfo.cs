using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class AssignCharacterP2CountCliqueConditionInfo : CliqueChallengeConditionInfo
{
	protected sealed override void OnInitParamInfoList()
	{
		AddParamInfo(ECliqueConditionParamType.CharacterName);
	}

	protected sealed override void OnAnalyzeParams(DelegateAcceptCondInfo _1)
	{
		AddParam(_1.P1);
	}

	public sealed override int GetMaxCount(DelegateAcceptCondInfo _1)
	{
		return _1.P2;
	}
}
