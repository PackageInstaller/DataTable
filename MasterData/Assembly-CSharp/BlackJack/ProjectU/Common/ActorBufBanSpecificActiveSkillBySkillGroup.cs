using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanSpecificActiveSkillBySkillGroup : ActorBufBase
{
	public ActorBufBanSpecificActiveSkillBySkillGroup(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024rK(ActorSkillBase _1)
	{
		foreach (SkillGroup item in _1._0024sCA())
		{
			if (m_confInfo.FuncParams.Contains((int)item))
			{
				return true;
			}
		}
		return false;
	}
}
