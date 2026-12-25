using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldHeal4SelfOnOverHeal : ActorBufShieldHeal4Targets, IActorBufTriggerOnOverHeal
{
	private int _0024fj;

	public ActorBufShieldHeal4SelfOnOverHeal(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override int _0024LnC()
	{
		return (int)(long)(new Fix64(_0024fj) * (new Fix64(_0024YR()) / Formula.Fix64_10000));
	}

	protected override int _0024mnC()
	{
		return 0;
	}

	protected override int _0024MnC()
	{
		return 0;
	}

	protected override int _0024nnC()
	{
		return 0;
	}

	protected override int _0024NnC()
	{
		return 0;
	}

	protected override int _0024onC()
	{
		return 0;
	}

	protected override int _0024OnC()
	{
		return 0;
	}

	protected override int _0024pnC()
	{
		return 0;
	}

	protected int _0024YR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public void _0024PnC(int p1)
	{
		if (p1 > 0)
		{
			_0024fj = p1;
			_0024QlC();
			int num = _0024zR();
			if (num >= 0)
			{
				int p2 = _0024ZR();
				ActorBufTriggerHelper._0024iU(m_owner, num, p2);
			}
		}
	}

	protected int _0024zR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return -1;
	}

	protected int _0024ZR()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return 0;
	}
}
