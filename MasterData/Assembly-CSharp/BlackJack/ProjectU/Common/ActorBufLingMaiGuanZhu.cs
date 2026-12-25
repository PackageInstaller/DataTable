using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufLingMaiGuanZhu : ActorBufBase
{
	public ActorBufLingMaiGuanZhu(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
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
