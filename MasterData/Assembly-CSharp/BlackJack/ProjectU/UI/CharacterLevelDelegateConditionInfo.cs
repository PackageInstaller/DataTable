using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterLevelDelegateConditionInfo : DelegateSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterLevel;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(EDelegateConditionParamType.Number);
	}

	public override bool Check(IStaticActor p1)
	{
		return p1._0024WgC() >= GetParam(0);
	}
}
