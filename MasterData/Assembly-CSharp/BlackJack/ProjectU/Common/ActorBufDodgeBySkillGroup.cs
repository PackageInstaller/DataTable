using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDodgeBySkillGroup : ActorBufBase
{
	public ActorBufDodgeBySkillGroup(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024gKB(ActorSkillBase p1)
	{
		if (p1 != null && m_confInfo.FuncParams.Count == 1)
		{
			return p1._0024vCA((SkillGroup)m_confInfo.FuncParams.get_Item(0));
		}
		return false;
	}
}
