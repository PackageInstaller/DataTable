using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilityOnStage : ActorBufSummonFacilityOnStageBase
{
	public ActorBufSummonFacilityOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024riC()
	{
		if (m_confInfo.FuncParams.Count > 10)
		{
			return m_confInfo.FuncParams.get_Item(10) > 0;
		}
		return false;
	}

	protected override bool _0024RiC()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11) > 0;
		}
		return false;
	}

	protected override bool _0024siC()
	{
		if (m_confInfo.FuncParams.Count > 12)
		{
			return m_confInfo.FuncParams.get_Item(12) > 0;
		}
		return false;
	}

	protected override bool _0024SiC()
	{
		if (m_confInfo.FuncParams.Count > 13)
		{
			return m_confInfo.FuncParams.get_Item(13) > 0;
		}
		return true;
	}
}
