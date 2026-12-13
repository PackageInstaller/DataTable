using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealSource2Damage : ActorBufBase
{
	public ActorBufHealSource2Damage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024op()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
