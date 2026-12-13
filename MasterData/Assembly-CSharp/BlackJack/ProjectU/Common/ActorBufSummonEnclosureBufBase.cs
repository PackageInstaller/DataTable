using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonEnclosureBufBase : ActorBufTriggerable
{
	protected ActorBufSummonEnclosureBufBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024UYC();
		if (_0024Et() == 0 && battleActorEnclosureBuf != null && battleActorEnclosureBuf.MasterID == _0024al()._0024EbC())
		{
			return battleActorEnclosureBuf.EnclosureLevel < battleActorEnclosureBuf.Config.MaxLevel;
		}
		return true;
	}

	protected override void _0024LFC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024UYC();
		if (battleActorEnclosureBuf == null || battleActorEnclosureBuf.MasterID != _0024al()._0024EbC())
		{
			_0024Dt(_0024et());
		}
		else if (_0024Et() == 0)
		{
			battleActorEnclosureBuf._0024MBA(_0024al());
		}
		else if (_0024Et() == 1)
		{
			_0024Dt(_0024et());
		}
		_0024El()._0024iZC();
	}

	private void _0024Dt(int _1)
	{
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		if (_0024El()._0024eAd(m_owner, _1, (int)m_owner._0024kbC(), m_owner._0024JbC(), m_owner._0024pbC().m_x, m_owner._0024pbC().m_y, 0, out var _2, out var _))
		{
			m_owner._0024Kab(m_owner, _2);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		m_owner._0024bab();
		_0024El()._0024JAd();
	}

	protected int _0024et()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Et()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}
}
