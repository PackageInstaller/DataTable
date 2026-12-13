using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterUseCountCliqueConditionInfo : CliqueChallengeConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterUseCount;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(ECliqueConditionParamType.Number);
	}

	protected override void OnAnalyzeParams(DelegateAcceptCondInfo _1)
	{
		AddParam(_1.P1);
	}

	public override int GetCount(IStaticActor _1)
	{
		return 1;
	}

	public override int GetMaxCount(DelegateAcceptCondInfo _1)
	{
		return _1.P1;
	}

	public override bool CheckCountComplete(int _1, int _1)
	{
		return _1 == _1;
	}
}
