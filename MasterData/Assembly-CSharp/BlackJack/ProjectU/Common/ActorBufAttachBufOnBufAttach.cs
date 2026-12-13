using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOnBufAttach : ActorBufTriggerable, IActorBufTriggerableWhenAttachBuf
{
	protected ActorBufBase m_triggerBuf;

	public ActorBufAttachBufOnBufAttach(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		ActorBufTriggerHelper._0024yu(m_owner, _0024Uk(), 1, -1, BufSrcType.BuffApply, m_owner, null, m_triggerBuf);
	}

	public void _0024xFC(ActorBufBase _1)
	{
		if (_1._0024wK() == _0024uk())
		{
			m_triggerBuf = _1;
			_0024WFC();
		}
	}

	public int _0024XFC()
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
