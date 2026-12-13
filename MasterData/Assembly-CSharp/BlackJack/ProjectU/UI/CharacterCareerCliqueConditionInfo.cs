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

	public override bool Check(IStaticActor _1)
	{
		return _1._0024ibC() == (CareerType)GetParam(0);
	}
}
