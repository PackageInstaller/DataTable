using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterCareerCliqueConditionInfo : CliqueSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterCareer;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(ECliqueConditionParamType.CharacterCareer);
	}

	public override bool Check(IStaticActor p1)
	{
		return p1._0024ZgC() == (CareerType)GetParam(0);
	}
}
