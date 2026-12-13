using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByOtherCharacterSkillCDNum : ActorBufPropertiesModifyCombat
{
	public ActorBufPropertiesModifyCombatByOtherCharacterSkillCDNum(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
	}

	protected override bool _0024jKC(PropertiesId _1, out Fix64 _1)
	{
		if (base._0024jKC(_1, out var _2))
		{
			_1 = _2 * new Fix64(_0024lQ());
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected int _0024lQ()
	{
		List<BattleActorChar> list = ActorBufTargetFilter._0024hBA(_0024El(), m_owner, _0024LQ(), _0024mQ(), -1, _1: false, null, this);
		int num = 0;
		foreach (BattleActorChar item in list)
		{
			foreach (ActorSkillBase item2 in item._0024fhC())
			{
				if (item2._0024XsC() != m_owner._0024jhC() && item2._0024YsC() > 0)
				{
					num++;
				}
			}
		}
		if (_0024MQ() == -1)
		{
			return num;
		}
		if (num >= _0024MQ())
		{
			return _0024MQ();
		}
		return num;
	}

	private int _0024LQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024mQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024MQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
