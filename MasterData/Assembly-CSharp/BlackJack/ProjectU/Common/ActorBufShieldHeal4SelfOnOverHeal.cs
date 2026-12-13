using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldHeal4SelfOnOverHeal : ActorBufShieldHeal4Targets, IActorBufTriggerOnOverHeal
{
	private int _0024Ej;

	public ActorBufShieldHeal4SelfOnOverHeal(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override int _0024omC()
	{
		return (int)(long)(new Fix64(_0024Ej) * (new Fix64(_0024XR()) / Formula.Fix64_10000));
	}

	protected override int _0024OmC()
	{
		return 0;
	}

	protected override int _0024pmC()
	{
		return 0;
	}

	protected override int _0024PmC()
	{
		return 0;
	}

	protected override int _0024qmC()
	{
		return 0;
	}

	protected override int _0024QmC()
	{
		return 0;
	}

	protected override int _0024rmC()
	{
		return 0;
	}

	protected override int _0024RmC()
	{
		return 0;
	}

	protected int _0024XR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public void _0024smC(int _1)
	{
		if (_1 > 0)
		{
			_0024Ej = _1;
			_0024tkC();
			int num = _0024yR();
			if (num >= 0)
			{
				int num2 = _0024YR();
				ActorBufTriggerHelper._0024GU(m_owner, num, num2);
			}
		}
	}

	protected int _0024yR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return -1;
	}

	protected int _0024YR()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return 0;
	}
}
