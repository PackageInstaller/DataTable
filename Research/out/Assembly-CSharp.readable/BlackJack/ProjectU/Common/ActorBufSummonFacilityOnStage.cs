using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilityOnStage : ActorBufSummonFacilityOnStageBase
{
	public ActorBufSummonFacilityOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024mNC()
	{
		if (m_confInfo.FuncParams.Count > 10)
		{
			return m_confInfo.FuncParams.get_Item(10) > 0;
		}
		return false;
	}

	protected override bool _0024MNC()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11) > 0;
		}
		return false;
	}

	protected override bool _0024nNC()
	{
		if (m_confInfo.FuncParams.Count > 12)
		{
			return m_confInfo.FuncParams.get_Item(12) > 0;
		}
		return false;
	}

	protected override bool _0024NNC()
	{
		if (m_confInfo.FuncParams.Count > 13)
		{
			return m_confInfo.FuncParams.get_Item(13) > 0;
		}
		return true;
	}
}
