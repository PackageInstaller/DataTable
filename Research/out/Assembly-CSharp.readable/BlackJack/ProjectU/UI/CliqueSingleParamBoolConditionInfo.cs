using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class CliqueSingleParamBoolConditionInfo : CliqueBoolConditionInfo
{
	protected override void OnAnalyzeParams(DelegateAcceptCondInfo p1)
	{
		AddParam(p1.P1);
	}
}
