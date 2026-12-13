using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByOtherCharacter : ActorBufPropertiesModifyCombat
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufPropertiesModifyCombatByOtherCharacter(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024CQ(), _0024dQ(), _0024DQ());
	}

	protected override bool _0024MgC(PropertiesId _1, out Fix64 _1)
	{
		if (base._0024MgC(_1, out var _2))
		{
			_1 = _2 * new Fix64(_0024cQ());
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected int _0024cQ()
	{
		int num = ActorBufTargetFilter._0024TT(_0024El(), m_owner, _0024CQ(), _0024dQ(), this);
		if (_0024DQ() == -1)
		{
			return num;
		}
		if (num >= _0024DQ())
		{
			return _0024DQ();
		}
		return num;
	}

	private int _0024CQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024dQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024DQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
