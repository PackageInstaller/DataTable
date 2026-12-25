using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanSpecificActiveSkill : ActorBufBase
{
	public ActorBufBanSpecificActiveSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024QK(int p1)
	{
		return m_confInfo.FuncParams.Contains(p1);
	}
}
