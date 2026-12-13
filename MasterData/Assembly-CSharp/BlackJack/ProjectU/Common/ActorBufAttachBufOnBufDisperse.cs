using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOnBufDisperse : ActorBufTriggerable, IActorBufTriggerableWhenDetachBuf
{
	protected ActorBufBase m_triggerBuf;

	public ActorBufAttachBufOnBufDisperse(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		ActorBufTriggerHelper._0024Xu(m_owner, _0024Vk(), 1, -1, BufSrcType.BuffApply, m_owner, null, m_triggerBuf);
	}

	public void _0024UkC(ActorBufBase _1)
	{
		if (_1._0024wK() == _0024vk())
		{
			m_triggerBuf = _1;
			_0024tkC();
		}
	}

	protected int _0024vk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Vk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
