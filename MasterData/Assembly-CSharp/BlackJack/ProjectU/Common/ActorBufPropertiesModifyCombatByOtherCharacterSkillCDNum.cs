using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByOtherCharacterSkillCDNum : ActorBufPropertiesModifyCombat
{
	public ActorBufPropertiesModifyCombatByOtherCharacterSkillCDNum(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
	}

	protected override bool _0024GLC(PropertiesId p1, out Fix64 p2)
	{
		if (base._0024GLC(p1, out var p3))
		{
			p2 = p3 * new Fix64(_0024mQ());
			return true;
		}
		p2 = Fix64.Zero;
		return false;
	}

	protected int _0024mQ()
	{
		List<BattleActorChar> list = ActorBufTargetFilter._0024vT(_0024El(), m_owner, _0024MQ(), _0024nQ(), -1, p6: false, null, this);
		int num = 0;
		foreach (BattleActorChar item in list)
		{
			foreach (ActorSkillBase item2 in item._0024biC())
			{
				if (item2._0024wtC() != m_owner._0024fiC() && item2._0024xtC() > 0)
				{
					num++;
				}
			}
		}
		if (_0024NQ() == -1)
		{
			return num;
		}
		if (num >= _0024NQ())
		{
			return _0024NQ();
		}
		return num;
	}

	private int _0024MQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024nQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024NQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
