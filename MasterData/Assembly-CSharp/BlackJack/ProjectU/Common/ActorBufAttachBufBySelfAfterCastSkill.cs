using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelfAfterCastSkill : ActorBufAttachBufBySelf
{
	protected override bool IsParallelAttach
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 5)
			{
				return m_confInfo.FuncParams.get_Item(5) != 0;
			}
			return false;
		}
	}

	public ActorBufAttachBufBySelfAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}
}
