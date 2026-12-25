using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilityBySelfOnStageBase : ActorBufSummonFacilityBySelf
{
	protected ActorBufSummonFacilityBySelfOnStageBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override int _0024jNC()
	{
		if (m_confInfo.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(6);
	}
}
