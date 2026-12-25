using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByBufCategorySet : ActorBufPropertiesModifyCombat
{
	public ActorBufPropertiesModifyCombatByBufCategorySet(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GLC(PropertiesId p1, out Fix64 p2)
	{
		if (base._0024GLC(p1, out var p3))
		{
			p2 = p3 * new Fix64(_0024Zq());
			return true;
		}
		p2 = Fix64.Zero;
		return false;
	}

	protected int _0024Zq()
	{
		int num = m_owner.BattleActorBufContainer._0024ZhC(_0024aQ());
		if (_0024AQ() == -1)
		{
			return num;
		}
		if (num >= _0024AQ())
		{
			return _0024AQ();
		}
		return num;
	}

	private int _0024aQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024AQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
