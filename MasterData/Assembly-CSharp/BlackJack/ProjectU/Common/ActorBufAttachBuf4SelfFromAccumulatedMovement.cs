using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfFromAccumulatedMovement : ActorBufAttachBuf
{
	private int _0024bH;

	public ActorBufAttachBuf4SelfFromAccumulatedMovement(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	public void _0024Bk()
	{
		_0024bH = _0024Ck();
		_0024QlC();
	}

	public void _0024ck(int p1)
	{
		_0024bH = p1;
	}

	protected override void _0024FlC()
	{
		m_owner._0024hAb();
		int num = _0024bH;
		_0024bH = 0;
		BattleActorChar owner = m_owner;
		ActorBufBase actorBufBase = owner._0024ihC(_0024llC());
		if (actorBufBase == null && num > 0)
		{
			ActorBufTriggerHelper._0024zu(owner, _0024llC(), 0, -1, BufSrcType.BuffApply, m_owner, null, this);
			actorBufBase = owner._0024ihC(_0024llC());
		}
		bool flag = false;
		bool flag2 = true;
		if (actorBufBase != null && actorBufBase._0024xK() + num >= _0024MlC())
		{
			flag = true;
			owner.BattleActorBufContainer._0024bHC(actorBufBase);
			flag2 = false;
		}
		if (flag)
		{
			ActorBufTriggerHelper._0024zu(owner, _0024nlC(), 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		if (flag2 && num > 0)
		{
			ActorBufTriggerHelper._0024zu(owner, _0024llC(), num, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		m_owner._0024hAb();
	}

	protected virtual int _0024MlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual int _0024nlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Ck()
	{
		return m_owner._0024YJC();
	}
}
