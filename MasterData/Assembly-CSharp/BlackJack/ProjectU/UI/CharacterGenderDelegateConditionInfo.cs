using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterGenderDelegateConditionInfo : DelegateSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterGender;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(EDelegateConditionParamType.CharacterGender);
	}

	public override bool Check(IStaticActor _1)
	{
		return _1._0024HbC() == (ActorGender)GetParam(0);
	}
}
