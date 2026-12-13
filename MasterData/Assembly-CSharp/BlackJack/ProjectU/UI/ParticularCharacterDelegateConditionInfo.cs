using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class ParticularCharacterDelegateConditionInfo : DelegateSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_ParticularCharacter;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(EDelegateConditionParamType.CharacterName);
	}

	public override bool Check(IStaticActor _1)
	{
		return _1._0024QeC() == GetParam(0);
	}
}
