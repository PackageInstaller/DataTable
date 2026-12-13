using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompShrine : GamePlayerCompShrineBase, IGamePlayerCompShrine, IGamePlayerCompShrineBase, IGamePlayerShrineBase, IGamePlayerComp, IGamePlayerShrine
{
	private IShrineDataContainer _0024PCb;

	public GamePlayerCompShrine(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024PCb = m_dcBase as IShrineDataContainer;
		return true;
	}

	public ShrineState _0024Hwd()
	{
		if (m_dcBase._0024yaE() != ShrineState.None)
		{
			return m_dcBase._0024yaE();
		}
		return m_dcBase._0024xaE();
	}

	public void _0024iwd(int _1 = 0)
	{
		if (_1 > 0)
		{
			_0024PCb._0024bAE(_0024PCb._0024VaE(), _1);
		}
		_0024PCb._0024XaE(ShrineState.None);
		if (_0024EFc())
		{
			_0024PCb._0024WaE(ShrineState.AccumulateReward);
		}
		else
		{
			_0024PCb._0024WaE(ShrineState.Demand);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ShrineFinishTribute));
		_0024lPB("OnGetLastRewardSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024PCb._0024xaE(), _0024utD(), _0024PCb._0024saE(), _0024PCb._0024uaE(), _0024PCb._0024yaE(), _0024PCb._0024VaE());
	}

	public void _0024Iwd(int _1 = 0)
	{
		if (_1 > 0)
		{
			_0024PCb._0024bAE(_0024PCb._0024saE(), _1);
		}
		_0024PCb._0024YaE(_0024PCb._0024saE());
		if (_0024EFc())
		{
			_0024PCb._0024WaE(ShrineState.AccumulateReward);
		}
		else if (_0024PCb._0024saE() < ConfigDataShrineReward.GetDailyTributeTimesMax())
		{
			_0024PCb._0024WaE(ShrineState.Demand);
		}
		else
		{
			_0024PCb._0024WaE(ShrineState.Concealment);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ShrineFinishTribute));
		_0024lPB("OnGetShrineDailyRewardSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024PCb._0024xaE(), _0024utD(), _0024PCb._0024saE(), _0024PCb._0024uaE(), _0024PCb._0024yaE(), _0024PCb._0024VaE());
	}

	public void _0024jwd()
	{
		int iD = _0024fFc().ID;
		_0024PCb._0024aAE(iD);
		if (_0024PCb._0024saE() == ConfigDataShrineReward.GetDailyTributeTimesMax())
		{
			_0024PCb._0024WaE(ShrineState.Concealment);
		}
		else
		{
			_0024PCb._0024WaE(ShrineState.Demand);
		}
		_0024lPB("OnGetShrineAccumulateRewarSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024PCb._0024xaE(), _0024utD(), _0024PCb._0024saE(), _0024PCb._0024uaE(), _0024PCb._0024yaE(), _0024PCb._0024VaE());
	}

	public int _0024Jwd()
	{
		if (_0024PCb._0024yaE() != ShrineState.None)
		{
			return _0024PCb._0024BAE(_0024PCb._0024VaE());
		}
		return _0024PCb._0024BAE(_0024PCb._0024saE());
	}

	public int _0024kwd()
	{
		ConfigDataShrineReward configDataShrineReward = ((_0024PCb._0024yaE() == ShrineState.None) ? ConfigDataLoader.Instance.GetConfigDataShrineReward(_0024PCb._0024saE()) : ConfigDataLoader.Instance.GetConfigDataShrineReward(_0024PCb._0024VaE()));
		if (configDataShrineReward == null)
		{
			return 0;
		}
		return configDataShrineReward.OnlineTime * 1000;
	}

	public int _0024Kwd()
	{
		if (_0024PCb._0024yaE() != ShrineState.None)
		{
			return _0024PCb._0024VaE();
		}
		return _0024PCb._0024saE();
	}

	public int _0024lwd()
	{
		return ConfigDataShrineReward.GetDailyTributeTimesMax() - _0024PCb._0024saE();
	}

	public void _0024Lwd(int _1)
	{
		_0024DFc(_1);
	}
}
