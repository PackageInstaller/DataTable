using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompShrine : GamePlayerCompShrineBase, IGamePlayerCompShrine, IGamePlayerCompShrineBase, IGamePlayerShrineBase, IGamePlayerComp, IGamePlayerShrine
{
	private IShrineDataContainer _0024Jfb;

	public GamePlayerCompShrine(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024Jfb = m_dcBase as IShrineDataContainer;
		return true;
	}

	public ShrineState _0024TBD()
	{
		if (m_dcBase._0024xiE() != ShrineState.None)
		{
			return m_dcBase._0024xiE();
		}
		return m_dcBase._0024wiE();
	}

	public void _0024uBD(int p1 = 0)
	{
		if (p1 > 0)
		{
			_0024Jfb._0024aIE(_0024Jfb._0024UiE(), p1);
		}
		_0024Jfb._0024WiE(ShrineState.None);
		if (_0024sIc())
		{
			_0024Jfb._0024ViE(ShrineState.AccumulateReward);
		}
		else
		{
			_0024Jfb._0024ViE(ShrineState.Demand);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ShrineFinishTribute));
		_0024OrB("OnGetLastRewardSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024Jfb._0024wiE(), _0024NZD(), _0024Jfb._0024riE(), _0024Jfb._0024tiE(), _0024Jfb._0024xiE(), _0024Jfb._0024UiE());
	}

	public void _0024UBD(int p1 = 0)
	{
		if (p1 > 0)
		{
			_0024Jfb._0024aIE(_0024Jfb._0024riE(), p1);
		}
		_0024Jfb._0024XiE(_0024Jfb._0024riE());
		if (_0024sIc())
		{
			_0024Jfb._0024ViE(ShrineState.AccumulateReward);
		}
		else if (_0024Jfb._0024riE() < ConfigDataShrineReward.GetDailyTributeTimesMax())
		{
			_0024Jfb._0024ViE(ShrineState.Demand);
		}
		else
		{
			_0024Jfb._0024ViE(ShrineState.Concealment);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ShrineFinishTribute));
		_0024OrB("OnGetShrineDailyRewardSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024Jfb._0024wiE(), _0024NZD(), _0024Jfb._0024riE(), _0024Jfb._0024tiE(), _0024Jfb._0024xiE(), _0024Jfb._0024UiE());
	}

	public void _0024vBD()
	{
		int iD = _0024SIc().ID;
		_0024Jfb._0024ziE(iD);
		if (_0024Jfb._0024riE() == ConfigDataShrineReward.GetDailyTributeTimesMax())
		{
			_0024Jfb._0024ViE(ShrineState.Concealment);
		}
		else
		{
			_0024Jfb._0024ViE(ShrineState.Demand);
		}
		_0024OrB("OnGetShrineAccumulateRewarSuccess ShrineState={0} CurShrineTributePeriod={1} DailyTributeTimes={2} AccumulateTimes={3} LastShrineState={4} LastTributeTimes={5}", _0024Jfb._0024wiE(), _0024NZD(), _0024Jfb._0024riE(), _0024Jfb._0024tiE(), _0024Jfb._0024xiE(), _0024Jfb._0024UiE());
	}

	public int _0024VBD()
	{
		if (_0024Jfb._0024xiE() != ShrineState.None)
		{
			return _0024Jfb._0024AIE(_0024Jfb._0024UiE());
		}
		return _0024Jfb._0024AIE(_0024Jfb._0024riE());
	}

	public int _0024wBD()
	{
		ConfigDataShrineReward configDataShrineReward = ((_0024Jfb._0024xiE() == ShrineState.None) ? ConfigDataLoader.Instance.GetConfigDataShrineReward(_0024Jfb._0024riE()) : ConfigDataLoader.Instance.GetConfigDataShrineReward(_0024Jfb._0024UiE()));
		if (configDataShrineReward == null)
		{
			return 0;
		}
		return configDataShrineReward.OnlineTime * 1000;
	}

	public int _0024WBD()
	{
		if (_0024Jfb._0024xiE() != ShrineState.None)
		{
			return _0024Jfb._0024UiE();
		}
		return _0024Jfb._0024riE();
	}

	public int _0024xBD()
	{
		return ConfigDataShrineReward.GetDailyTributeTimesMax() - _0024Jfb._0024riE();
	}

	public void _0024XBD(int p1)
	{
		_0024rIc(p1);
	}
}
