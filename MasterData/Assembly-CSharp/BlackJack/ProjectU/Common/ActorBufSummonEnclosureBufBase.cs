using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonEnclosureBufBase : ActorBufTriggerable
{
	protected ActorBufSummonEnclosureBufBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024Wdd();
		if (_0024et() == 0 && battleActorEnclosureBuf != null && battleActorEnclosureBuf.MasterID == _0024al()._0024AFC())
		{
			return battleActorEnclosureBuf.EnclosureLevel < battleActorEnclosureBuf.Config.MaxLevel;
		}
		return true;
	}

	protected override void _0024ikC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024Wdd();
		if (battleActorEnclosureBuf == null || battleActorEnclosureBuf.MasterID != _0024al()._0024AFC())
		{
			_0024dt(_0024Dt());
		}
		else if (_0024et() == 0)
		{
			battleActorEnclosureBuf._0024lBA(_0024al());
		}
		else if (_0024et() == 1)
		{
			_0024dt(_0024Dt());
		}
		_0024El()._0024ked();
	}

	private void _0024dt(int _1)
	{
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		if (_0024El()._0024gfd(m_owner, _1, (int)m_owner._0024gFC(), m_owner._0024FFC(), m_owner._0024lFC().m_x, m_owner._0024lFC().m_y, 0, out var _2, out var _))
		{
			m_owner._0024mab(m_owner, _2);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		m_owner._0024Cab();
		_0024El()._0024Lfd();
	}

	protected int _0024Dt()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024et()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}
}
