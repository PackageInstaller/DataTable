using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanSpecificActiveSkill : ActorBufBase
{
	public ActorBufBanSpecificActiveSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024QK(int _1)
	{
		return m_confInfo.FuncParams.Contains(_1);
	}
}
