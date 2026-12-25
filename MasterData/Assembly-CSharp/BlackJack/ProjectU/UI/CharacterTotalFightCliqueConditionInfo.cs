using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterTotalFightCliqueConditionInfo : CliqueChallengeConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterTotalFight;

	public override int GetCount(IStaticActor p1)
	{
		return p1._0024AKC();
	}

	public override int GetMaxCount(DelegateAcceptCondInfo p1)
	{
		return p1.P1;
	}

	public override bool CheckCountComplete(int p1, int p2)
	{
		return p1 >= p2;
	}
}
