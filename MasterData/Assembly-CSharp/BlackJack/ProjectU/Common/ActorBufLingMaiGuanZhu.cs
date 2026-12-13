using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufLingMaiGuanZhu : ActorBufBase
{
	public ActorBufLingMaiGuanZhu(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024AP()
	{
		if (m_confInfo.FuncParams.Count <= 0)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(0) * _0024xK();
	}
}
