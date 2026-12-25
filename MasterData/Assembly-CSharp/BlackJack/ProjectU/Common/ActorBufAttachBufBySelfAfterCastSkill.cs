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

	public ActorBufAttachBufBySelfAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}
}
