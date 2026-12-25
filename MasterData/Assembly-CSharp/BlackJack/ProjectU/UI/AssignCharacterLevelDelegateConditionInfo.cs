using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class AssignCharacterLevelDelegateConditionInfo : AssignCharacterP2CountDelegateConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_AssignCharacterLevel;

	public override int GetCount(IStaticActor p1)
	{
		if (p1._0024IJC() == GetParam(0))
		{
			return p1._0024WgC();
		}
		return 0;
	}

	public override bool CheckCountComplete(int p1, int p2)
	{
		return p1 >= p2;
	}
}
