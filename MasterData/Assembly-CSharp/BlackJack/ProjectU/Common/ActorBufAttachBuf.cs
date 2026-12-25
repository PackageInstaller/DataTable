using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBuf : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		switch (_0024JlC())
		{
		case 0:
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024klC());
			return;
		case 2:
			if (m_srcActorChar != null)
			{
				m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_srcActorChar);
				return;
			}
			break;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024klC(), _0024KlC());
	}

	protected virtual int _0024JlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024klC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual int _0024KlC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
