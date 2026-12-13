using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonWeatherBufBase : ActorBufTriggerable
{
	protected ActorBufSummonWeatherBufBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (_0024lT() == 0)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = _0024El()._0024TYC();
			if (battleActorWeatherBuf != null && battleActorWeatherBuf.MasterID == _0024al()._0024EbC() && battleActorWeatherBuf.WeatherLevel >= battleActorWeatherBuf.Config.MaxLevel)
			{
				return false;
			}
		}
		return true;
	}

	protected override void _0024LFC()
	{
		BattleActorWeatherBuf battleActorWeatherBuf = _0024El()._0024TYC();
		if (battleActorWeatherBuf == null || battleActorWeatherBuf.MasterID != _0024al()._0024EbC())
		{
			_0024kT(_0024KT());
		}
		else if (_0024lT() == 0)
		{
			battleActorWeatherBuf._0024lcA(_0024al());
		}
		else if (_0024lT() == 1)
		{
			_0024kT(_0024KT());
		}
		((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
	}

	private void _0024kT(int _1)
	{
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		if (_0024El()._0024DAd(m_owner, _1, (int)m_owner._0024kbC(), m_owner._0024JbC(), m_owner._0024pbC().m_x, m_owner._0024pbC().m_y, 0, out var _2, out var _) && _2 is BattleActorWeatherBuf)
		{
			m_owner._0024Kab(m_owner, _2);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		m_owner._0024bab();
		_0024El()._0024JAd();
	}

	protected int _0024KT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024lT()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}
}
