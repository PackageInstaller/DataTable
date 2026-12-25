using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOnBufDisperse : ActorBufTriggerable, IActorBufTriggerableWhenDetachBuf
{
	protected ActorBufBase m_triggerBuf;

	public ActorBufAttachBufOnBufDisperse(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ActorBufTriggerHelper._0024zu(m_owner, _0024Vk(), 1, -1, BufSrcType.BuffApply, m_owner, null, m_triggerBuf);
	}

	public void _0024slC(ActorBufBase p1)
	{
		if (p1._0024wK() == _0024vk())
		{
			m_triggerBuf = p1;
			_0024QlC();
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
