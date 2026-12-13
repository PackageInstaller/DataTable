using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBeforeCastSkill : ActorBufAttachBuf
{
	protected override bool IsParallelAttach
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 6)
			{
				return m_confInfo.FuncParams.get_Item(6) > 0;
			}
			return false;
		}
	}

	public ActorBufAttachBufBeforeCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024OkC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}
}
