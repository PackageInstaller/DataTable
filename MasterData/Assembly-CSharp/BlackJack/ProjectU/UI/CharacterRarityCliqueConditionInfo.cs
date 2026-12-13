using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterRarityCliqueConditionInfo : CliqueSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterRarity;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(ECliqueConditionParamType.CharacterRarity);
	}

	public override bool Check(IStaticActor _1)
	{
		return _1._0024EFC() == (Rarity)GetParam(0);
	}
}
