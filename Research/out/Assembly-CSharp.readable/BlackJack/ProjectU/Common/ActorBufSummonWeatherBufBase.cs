using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonWeatherBufBase : ActorBufTriggerable
{
	protected ActorBufSummonWeatherBufBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (_0024mT() == 0)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = _0024El()._0024Xed();
			if (battleActorWeatherBuf != null && battleActorWeatherBuf.MasterID == _0024al()._0024wgC() && battleActorWeatherBuf.WeatherLevel >= battleActorWeatherBuf.Config.MaxLevel)
			{
				return false;
			}
		}
		return true;
	}

	protected override void _0024FlC()
	{
		BattleActorWeatherBuf battleActorWeatherBuf = _0024El()._0024Xed();
		if (battleActorWeatherBuf == null || battleActorWeatherBuf.MasterID != _0024al()._0024wgC())
		{
			_0024lT(_0024LT());
		}
		else if (_0024mT() == 0)
		{
			battleActorWeatherBuf._0024NcA(_0024al());
		}
		else if (_0024mT() == 1)
		{
			_0024lT(_0024LT());
		}
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
	}

	private void _0024lT(int p1)
	{
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		if (_0024El()._0024Hgd(m_owner, p1, (int)m_owner._0024BGC(), m_owner._0024bGC(), m_owner._0024GGC().m_x, m_owner._0024GGC().m_y, 0, out var p2, out var _) && p2 is BattleActorWeatherBuf)
		{
			m_owner._0024QAb(m_owner, p2);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		m_owner._0024hAb();
		_0024El()._0024Ngd();
	}

	protected int _0024LT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024mT()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}
}
