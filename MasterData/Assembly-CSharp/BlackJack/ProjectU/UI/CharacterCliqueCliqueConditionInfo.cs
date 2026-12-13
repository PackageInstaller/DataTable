using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterCliqueCliqueConditionInfo : CliqueSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterClique;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(ECliqueConditionParamType.CharacterClique);
	}

	public override bool Check(IStaticActor _1)
	{
		return _1._0024hbC().Contains((CliqueType)GetParam(0));
	}
}
