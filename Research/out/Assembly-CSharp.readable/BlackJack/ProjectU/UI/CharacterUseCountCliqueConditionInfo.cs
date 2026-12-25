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

	protected override void OnAnalyzeParams(DelegateAcceptCondInfo p1)
	{
		AddParam(p1.P1);
	}

	public override int GetCount(IStaticActor p1)
	{
		return 1;
	}

	public override int GetMaxCount(DelegateAcceptCondInfo p1)
	{
		return p1.P1;
	}

	public override bool CheckCountComplete(int p1, int p2)
	{
		return p1 == p2;
	}
}
