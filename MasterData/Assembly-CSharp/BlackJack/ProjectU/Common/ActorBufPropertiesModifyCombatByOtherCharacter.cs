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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024cQ(), _0024CQ(), _0024dQ());
	}

	protected override bool _0024jKC(PropertiesId _1, out Fix64 _1)
	{
		if (base._0024jKC(_1, out var _2))
		{
			_1 = _2 * new Fix64(_0024BQ());
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected int _0024BQ()
	{
		int num = ActorBufTargetFilter._0024tT(_0024El(), m_owner, _0024cQ(), _0024CQ(), this);
		if (_0024dQ() == -1)
		{
			return num;
		}
		if (num >= _0024dQ())
		{
			return _0024dQ();
		}
		return num;
	}

	private int _0024cQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024CQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024dQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
