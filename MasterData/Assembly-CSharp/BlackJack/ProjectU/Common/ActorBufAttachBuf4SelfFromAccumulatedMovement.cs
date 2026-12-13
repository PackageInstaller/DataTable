using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfFromAccumulatedMovement : ActorBufAttachBuf
{
	private int _0024AH;

	public ActorBufAttachBuf4SelfFromAccumulatedMovement(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	public void _0024Bk()
	{
		_0024AH = _0024Ck();
		_0024tkC();
	}

	public void _0024ck(int _1)
	{
		_0024AH = _1;
	}

	protected override void _0024ikC()
	{
		m_owner._0024Cab();
		int num = _0024AH;
		_0024AH = 0;
		BattleActorChar owner = m_owner;
		ActorBufBase actorBufBase = owner._0024mgC(_0024NkC());
		if (actorBufBase == null && num > 0)
		{
			ActorBufTriggerHelper._0024Xu(owner, _0024NkC(), 0, -1, BufSrcType.BuffApply, m_owner, null, this);
			actorBufBase = owner._0024mgC(_0024NkC());
		}
		bool flag = false;
		bool flag2 = true;
		if (actorBufBase != null && actorBufBase._0024xK() + num >= _0024pkC())
		{
			flag = true;
			owner.BattleActorBufContainer._0024fGC(actorBufBase);
			flag2 = false;
		}
		if (flag)
		{
			ActorBufTriggerHelper._0024Xu(owner, _0024PkC(), 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		if (flag2 && num > 0)
		{
			ActorBufTriggerHelper._0024Xu(owner, _0024NkC(), num, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		m_owner._0024Cab();
	}

	protected virtual int _0024pkC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual int _0024PkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Ck()
	{
		return m_owner._0024CjC();
	}
}
