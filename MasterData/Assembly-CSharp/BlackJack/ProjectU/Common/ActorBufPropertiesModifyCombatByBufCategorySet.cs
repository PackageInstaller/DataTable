using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByBufCategorySet : ActorBufPropertiesModifyCombat
{
	public ActorBufPropertiesModifyCombatByBufCategorySet(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MgC(PropertiesId _1, out Fix64 _1)
	{
		if (base._0024MgC(_1, out var _2))
		{
			_1 = _2 * new Fix64(_0024zq());
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected int _0024zq()
	{
		int num = m_owner.BattleActorBufContainer._0024icC(_0024Zq());
		if (_0024aQ() == -1)
		{
			return num;
		}
		if (num >= _0024aQ())
		{
			return _0024aQ();
		}
		return num;
	}

	private int _0024Zq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024aQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
