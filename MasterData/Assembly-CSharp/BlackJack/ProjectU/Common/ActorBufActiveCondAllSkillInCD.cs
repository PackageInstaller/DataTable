using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAllSkillInCD : ActorBufActiveCondBase
{
	public ActorBufActiveCondAllSkillInCD(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1._0024al() == null || p1._0024al()._0024biC() == null)
		{
			return false;
		}
		int num = p1._0024al()._0024ciC();
		int num2 = p1._0024al()._0024CiC(0);
		if (p1._0024al()._0024fiC() != 0)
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
