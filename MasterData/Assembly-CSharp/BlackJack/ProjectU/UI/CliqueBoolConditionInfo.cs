using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public abstract class CliqueBoolConditionInfo : CliqueChallengeConditionInfo
{
	public override int GetCount(IStaticActor _1)
	{
		if (Check(_1))
		{
			return 1;
		}
		return 0;
	}

	public override bool CheckCountComplete(int _1, int _1)
	{
		return _1 >= _1;
	}

	public abstract bool Check(IStaticActor _1);
}
