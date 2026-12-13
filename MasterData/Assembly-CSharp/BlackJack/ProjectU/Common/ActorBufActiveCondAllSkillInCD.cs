using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAllSkillInCD : ActorBufActiveCondBase
{
	public ActorBufActiveCondAllSkillInCD(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (_1._0024al() == null || _1._0024al()._0024JCC() == null)
		{
			return false;
		}
		int num = _1._0024al()._0024KCC();
		int num2 = _1._0024al()._0024lCC(0);
		if (_1._0024al()._0024NCC() != 0)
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
