using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealSource2Damage : ActorBufBase
{
	public ActorBufHealSource2Damage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public int _0024op()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
