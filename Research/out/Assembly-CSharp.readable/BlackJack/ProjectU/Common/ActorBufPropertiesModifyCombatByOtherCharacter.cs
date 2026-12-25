using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByOtherCharacter : ActorBufPropertiesModifyCombat
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufPropertiesModifyCombatByOtherCharacter(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024dQ(), _0024DQ(), _0024eQ());
	}

	protected override bool _0024GLC(PropertiesId p1, out Fix64 p2)
	{
		if (base._0024GLC(p1, out var p3))
		{
			p2 = p3 * new Fix64(_0024CQ());
			return true;
		}
		p2 = Fix64.Zero;
		return false;
	}

	protected int _0024CQ()
	{
		int num = ActorBufTargetFilter._0024UT(_0024El(), m_owner, _0024dQ(), _0024DQ(), this);
		if (_0024eQ() == -1)
		{
			return num;
		}
		if (num >= _0024eQ())
		{
			return _0024eQ();
		}
		return num;
	}

	private int _0024dQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024DQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024eQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
