using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAllSkillInCD : ActorBufActiveCondBase
{
	public ActorBufActiveCondAllSkillInCD(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1._0024al() == null || _1._0024al()._0024fhC() == null)
		{
			return false;
		}
		int num = _1._0024al()._0024ghC();
		int num2 = _1._0024al()._0024GhC(0);
		if (_1._0024al()._0024jhC() != 0)
		{
			if (num2 == 1)
			{
				return false;
			}
			return num == num2 - 1;
		}
		if (num2 == 0)
		{
			return false;
		}
		return num == num2;
	}
}
