using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public abstract class CliqueBoolConditionInfo : CliqueChallengeConditionInfo
{
	public override int GetCount(IStaticActor p1)
	{
		if (Check(p1))
		{
			return 1;
		}
		return 0;
	}

	public override bool CheckCountComplete(int p1, int p2)
	{
		return p1 >= p2;
	}

	public abstract bool Check(IStaticActor p1);
}
