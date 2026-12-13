using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompShrine : GamePlayerCompShrineBase, IGamePlayerCompShrine, IGamePlayerCompShrineBase, IGamePlayerShrineBase, IGamePlayerComp, IGamePlayerShrine
{
	private IShrineDataContainer _0024mEb;

	public GamePlayerCompShrine(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024mEb = m_dcBase as IShrineDataContainer;
		return true;
	}

	public ShrineState _0024RAD()
	{
		if (m_dcBase._0024GhE() != ShrineState.None)
		{
			return m_dcBase._0024GhE();
		}
		return m_dcBase._0024FhE();
	}

	public void _0024sAD(int _1 = 0)
	{
		if (_1 > 0)
		{
			_0024mEb._0024JhE(_0024mEb._0024ehE(), _1);
		}
		_0024mEb._0024ghE(ShrineState.None);
		if (_0024eic())
		{
			_0024mEb._0024fhE(ShrineState.AccumulateReward);
		}
		else
		{
			_0024mEb._0024fhE(ShrineState.Demand);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ShrineFinishTribute));
		_0024gQB("OnGetLastRewardSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024mEb._0024FhE(), _0024LYD(), _0024mEb._0024AhE(), _0024mEb._0024ChE(), _0024mEb._0024GhE(), _0024mEb._0024ehE());
	}

	public void _0024SAD(int _1 = 0)
	{
		if (_1 > 0)
		{
			_0024mEb._0024JhE(_0024mEb._0024AhE(), _1);
		}
		_0024mEb._0024hhE(_0024mEb._0024AhE());
		if (_0024eic())
		{
			_0024mEb._0024fhE(ShrineState.AccumulateReward);
		}
		else if (_0024mEb._0024AhE() < ConfigDataShrineReward.GetDailyTributeTimesMax())
		{
			_0024mEb._0024fhE(ShrineState.Demand);
		}
		else
		{
			_0024mEb._0024fhE(ShrineState.Concealment);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ShrineFinishTribute));
		_0024gQB("OnGetShrineDailyRewardSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024mEb._0024FhE(), _0024LYD(), _0024mEb._0024AhE(), _0024mEb._0024ChE(), _0024mEb._0024GhE(), _0024mEb._0024ehE());
	}

	public void _0024tAD()
	{
		int iD = _0024Eic().ID;
		_0024mEb._0024IhE(iD);
		if (_0024mEb._0024AhE() == ConfigDataShrineReward.GetDailyTributeTimesMax())
		{
			_0024mEb._0024fhE(ShrineState.Concealment);
		}
		else
		{
			_0024mEb._0024fhE(ShrineState.Demand);
		}
		_0024gQB("OnGetShrineAccumulateRewarSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024mEb._0024FhE(), _0024LYD(), _0024mEb._0024AhE(), _0024mEb._0024ChE(), _0024mEb._0024GhE(), _0024mEb._0024ehE());
	}

	public int _0024TAD()
	{
		if (_0024mEb._0024GhE() != ShrineState.None)
		{
			return _0024mEb._0024khE(_0024mEb._0024ehE());
		}
		return _0024mEb._0024khE(_0024mEb._0024AhE());
	}

	public int _0024uAD()
	{
		ConfigDataShrineReward configDataShrineReward = ((_0024mEb._0024GhE() == ShrineState.None) ? ConfigDataLoader.Instance.GetConfigDataShrineReward(_0024mEb._0024AhE()) : ConfigDataLoader.Instance.GetConfigDataShrineReward(_0024mEb._0024ehE()));
		if (configDataShrineReward == null)
		{
			return 0;
		}
		return configDataShrineReward.OnlineTime * 1000;
	}

	public int _0024UAD()
	{
		if (_0024mEb._0024GhE() != ShrineState.None)
		{
			return _0024mEb._0024ehE();
		}
		return _0024mEb._0024AhE();
	}

	public int _0024vAD()
	{
		return ConfigDataShrineReward.GetDailyTributeTimesMax() - _0024mEb._0024AhE();
	}

	public void _0024VAD(int _1)
	{
		_0024dic(_1);
	}
}
