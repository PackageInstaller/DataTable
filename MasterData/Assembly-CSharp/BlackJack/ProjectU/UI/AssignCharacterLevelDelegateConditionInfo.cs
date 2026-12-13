using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class AssignCharacterLevelDelegateConditionInfo : AssignCharacterP2CountDelegateConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_AssignCharacterLevel;

	public override int GetCount(IStaticActor _1)
	{
		if (_1._0024MIC() == GetParam(0))
		{
			return _1._0024bFC();
		}
		return 0;
	}

	public override bool CheckCountComplete(int _1, int _1)
	{
		return _1 >= _1;
	}
}
