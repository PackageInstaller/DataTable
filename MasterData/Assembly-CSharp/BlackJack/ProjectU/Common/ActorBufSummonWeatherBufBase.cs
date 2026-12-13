using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonWeatherBufBase : ActorBufTriggerable
{
	protected ActorBufSummonWeatherBufBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		if (_0024KT() == 0)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = _0024El()._0024Vdd();
			if (battleActorWeatherBuf != null && battleActorWeatherBuf.MasterID == _0024al()._0024AFC() && battleActorWeatherBuf.WeatherLevel >= battleActorWeatherBuf.Config.MaxLevel)
			{
				return false;
			}
		}
		return true;
	}

	protected override void _0024ikC()
	{
		BattleActorWeatherBuf battleActorWeatherBuf = _0024El()._0024Vdd();
		if (battleActorWeatherBuf == null || battleActorWeatherBuf.MasterID != _0024al()._0024AFC())
		{
			_0024JT(_0024kT());
		}
		else if (_0024KT() == 0)
		{
			battleActorWeatherBuf._0024IcA(_0024al());
		}
		else if (_0024KT() == 1)
		{
			_0024JT(_0024kT());
		}
		((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
	}

	private void _0024JT(int _1)
	{
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		if (_0024El()._0024Ffd(m_owner, _1, (int)m_owner._0024gFC(), m_owner._0024FFC(), m_owner._0024lFC().m_x, m_owner._0024lFC().m_y, 0, out var _2, out var _) && _2 is BattleActorWeatherBuf)
		{
			m_owner._0024mab(m_owner, _2);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		m_owner._0024Cab();
		_0024El()._0024Lfd();
	}

	protected int _0024kT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024KT()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}
}
