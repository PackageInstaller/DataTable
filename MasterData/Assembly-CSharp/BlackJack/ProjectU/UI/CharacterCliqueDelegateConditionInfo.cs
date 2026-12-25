using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterCliqueDelegateConditionInfo : DelegateSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterClique;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(EDelegateConditionParamType.CharacterClique);
	}

	public override bool Check(IStaticActor p1)
	{
		return p1._0024YgC().Contains((CliqueType)GetParam(0));
	}
}
