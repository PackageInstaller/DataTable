using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterFightCliqueConditionInfo : CliqueSingleParamBoolConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterFight;

	protected override void OnInitParamInfoList()
	{
		AddParamInfo(ECliqueConditionParamType.Number);
	}

	public override bool Check(IStaticActor p1)
	{
		return p1._0024AKC() >= GetParam(0);
	}
}
