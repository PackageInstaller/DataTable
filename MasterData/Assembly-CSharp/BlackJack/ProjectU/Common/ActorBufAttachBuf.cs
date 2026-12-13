using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBuf : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		switch (_0024mkC())
		{
		case 0:
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024MkC());
			return;
		case 2:
			if (m_srcActorChar != null)
			{
				m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_srcActorChar);
				return;
			}
			break;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024MkC(), _0024nkC());
	}

	protected virtual int _0024mkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024MkC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual int _0024nkC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024okC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
