using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class AssignCharacterP2CountDelegateConditionInfo : DelegateConditionInfo
{
	protected sealed override void OnInitParamInfoList()
	{
		AddParamInfo(EDelegateConditionParamType.CharacterName);
	}

	protected sealed override void OnAnalyzeParams(DelegateAcceptCondInfo p1)
	{
		AddParam(p1.P1);
	}

	public sealed override int GetMaxCount(DelegateAcceptCondInfo p1)
	{
		return p1.P2;
	}
}
