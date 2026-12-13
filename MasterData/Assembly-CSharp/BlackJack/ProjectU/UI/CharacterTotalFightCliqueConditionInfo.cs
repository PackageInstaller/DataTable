using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterTotalFightCliqueConditionInfo : CliqueChallengeConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_CharacterTotalFight;

	public override int GetCount(IStaticActor _1)
	{
		return _1._0024GfC();
	}

	public override int GetMaxCount(DelegateAcceptCondInfo _1)
	{
		return _1.P1;
	}

	public override bool CheckCountComplete(int _1, int _1)
	{
		return _1 >= _1;
	}
}
