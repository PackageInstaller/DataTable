using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class DelegateSingleParamBoolConditionInfo : DelegateBoolConditionInfo
{
	protected override void OnAnalyzeParams(DelegateAcceptCondInfo _1)
	{
		AddParam(_1.P1);
	}
}
