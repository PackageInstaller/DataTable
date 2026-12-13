using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class AssignCharacterFightDelegateConditionInfo : AssignCharacterP2CountDelegateConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_AssignCharacterFight;

	public override int GetCount(IStaticActor _1)
	{
		if (_1._0024MIC() == GetParam(0))
		{
			return _1._0024dJC();
		}
		return 0;
	}

	public override bool CheckCountComplete(int _1, int _1)
	{
		return _1 >= _1;
	}
}
