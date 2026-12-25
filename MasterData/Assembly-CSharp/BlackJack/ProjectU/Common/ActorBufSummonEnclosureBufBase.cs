using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonEnclosureBufBase : ActorBufTriggerable
{
	protected ActorBufSummonEnclosureBufBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024Yed();
		if (_0024ft() == 0 && battleActorEnclosureBuf != null && battleActorEnclosureBuf.MasterID == _0024al()._0024wgC())
		{
			return battleActorEnclosureBuf.EnclosureLevel < battleActorEnclosureBuf.Config.MaxLevel;
		}
		return true;
	}

	protected override void _0024FlC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024Yed();
		if (battleActorEnclosureBuf == null || battleActorEnclosureBuf.MasterID != _0024al()._0024wgC())
		{
			_0024et(_0024Et());
		}
		else if (_0024ft() == 0)
		{
			battleActorEnclosureBuf._0024pBA(_0024al());
		}
		else if (_0024ft() == 1)
		{
			_0024et(_0024Et());
		}
		_0024El()._0024mfd();
	}

	private void _0024et(int p1)
	{
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		if (_0024El()._0024igd(m_owner, p1, (int)m_owner._0024BGC(), m_owner._0024bGC(), m_owner._0024GGC().m_x, m_owner._0024GGC().m_y, 0, out var p2, out var _))
		{
			m_owner._0024QAb(m_owner, p2);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		m_owner._0024hAb();
		_0024El()._0024Ngd();
	}

	protected int _0024Et()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024ft()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}
}
