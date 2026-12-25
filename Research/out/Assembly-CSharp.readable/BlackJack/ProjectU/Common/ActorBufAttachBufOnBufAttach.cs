using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOnBufAttach : ActorBufTriggerable, IActorBufTriggerableWhenAttachBuf
{
	protected ActorBufBase m_triggerBuf;

	public ActorBufAttachBufOnBufAttach(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ActorBufTriggerHelper._0024zu(m_owner, _0024Uk(), 1, -1, BufSrcType.BuffApply, m_owner, null, m_triggerBuf);
	}

	public void _0024rlC(ActorBufBase p1)
	{
		if (p1._0024wK() == _0024uk())
		{
			m_triggerBuf = p1;
			_0024QlC();
		}
	}

	public int _0024RlC()
	{
		return 0;
	}

	protected int _0024uk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Uk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
