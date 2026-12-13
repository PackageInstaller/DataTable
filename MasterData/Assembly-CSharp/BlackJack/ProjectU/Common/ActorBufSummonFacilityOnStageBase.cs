using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilityOnStageBase : ActorBufSummonFacility
{
	protected ActorBufSummonFacilityOnStageBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override Grid2D? _0024piC(BattleActorBase _1)
	{
		if (_0024QiC())
		{
			return null;
		}
		return base._0024piC(_1);
	}

	protected override bool _0024PiC()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4) > 0;
		}
		return false;
	}

	protected override bool _0024liC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	protected override int _0024LiC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return 0;
	}

	protected override bool _0024miC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected override bool _0024qiC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8) > 0;
		}
		return false;
	}

	protected override bool _0024QiC()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}
}
