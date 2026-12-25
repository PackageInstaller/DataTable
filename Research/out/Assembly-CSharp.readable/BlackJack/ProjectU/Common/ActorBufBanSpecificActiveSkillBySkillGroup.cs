using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanSpecificActiveSkillBySkillGroup : ActorBufBase
{
	public ActorBufBanSpecificActiveSkillBySkillGroup(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024rK(ActorSkillBase p1)
	{
		foreach (SkillGroup item in p1._0024UCA())
		{
			if (m_confInfo.FuncParams.Contains((int)item))
			{
				return true;
			}
		}
		return false;
	}
}
