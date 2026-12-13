using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByBufCategorySet : ActorBufPropertiesModifyCombat
{
	public ActorBufPropertiesModifyCombatByBufCategorySet(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jKC(PropertiesId _1, out Fix64 _1)
	{
		if (base._0024jKC(_1, out var _2))
		{
			_1 = _2 * new Fix64(_0024Yq());
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected int _0024Yq()
	{
		int num = m_owner.BattleActorBufContainer._0024DGC(_0024zq());
		if (_0024Zq() == -1)
		{
			return num;
		}
		if (num >= _0024Zq())
		{
			return _0024Zq();
		}
		return num;
	}

	private int _0024zq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Zq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
