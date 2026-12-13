using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterRarityDelegateConditionInfo : DelegateSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterRarity;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(EDelegateConditionParamType.CharacterRarity);
	}

	public override bool Check(IStaticActor _1)
	{
		return _1._0024IbC() == (Rarity)GetParam(0);
	}
}
