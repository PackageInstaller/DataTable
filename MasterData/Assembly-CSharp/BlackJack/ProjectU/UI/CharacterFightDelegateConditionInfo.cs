using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterFightDelegateConditionInfo : DelegateSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterFight;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(EDelegateConditionParamType.Number);
	}

	public override bool Check(IStaticActor p1)
	{
		return p1._0024AKC() >= GetParam(0);
	}
}
