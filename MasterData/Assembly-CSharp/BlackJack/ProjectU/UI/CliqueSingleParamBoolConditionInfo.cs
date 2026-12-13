using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class CliqueSingleParamBoolConditionInfo : CliqueBoolConditionInfo
{
	protected override void OnAnalyzeParams(DelegateAcceptCondInfo _1)
	{
		AddParam(_1.P1);
	}
}
