using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class AssignCharacterStarDelegateConditionInfo : AssignCharacterP2CountDelegateConditionInfo
{
	public override DelegateCondType condType => DelegateCondType.DelegateCondType_AssignCharacterStar;

	public override int GetCount(IStaticActor p1)
	{
		if (p1._0024IJC() == GetParam(0))
		{
			return p1._0024xgC();
		}
		return 0;
	}

	public override bool CheckCountComplete(int p1, int p2)
	{
		return p1 >= p2;
	}
}
