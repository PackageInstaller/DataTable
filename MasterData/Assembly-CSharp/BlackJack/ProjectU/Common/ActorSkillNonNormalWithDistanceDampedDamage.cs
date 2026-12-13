using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithDistanceDampedDamage : ActorSkillNonNormalAttackBase
{
	[CompilerGenerated]
	private int _0024xO;

	[CompilerGenerated]
	private int _0024XO;

	[CompilerGenerated]
	private int _0024yO;

	public int P1
	{
		[CompilerGenerated]
		get
		{
			return _0024xO;
		}
		[CompilerGenerated]
		private set
		{
			_0024xO = value;
		}
	}

	public int P2
	{
		[CompilerGenerated]
		get
		{
			return _0024XO;
		}
		[CompilerGenerated]
		private set
		{
			_0024XO = value;
		}
	}

	public int P3
	{
		[CompilerGenerated]
		get
		{
			return _0024yO;
		}
		[CompilerGenerated]
		private set
		{
			_0024yO = value;
		}
	}

	public ActorSkillNonNormalWithDistanceDampedDamage(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		P1 = m_conf.FuncParams.get_Item(0);
		P2 = ((m_conf.FuncParams.Count > 1) ? m_conf.FuncParams.get_Item(1) : 0);
		P3 = ((m_conf.FuncParams.Count > 2) ? m_conf.FuncParams.get_Item(2) : 0);
	}

	public override void _0024gpC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, out DamageInfo _1, out HealInfo _1)
	{
		base._0024gpC(_1, _1, _1, _1, _1, out _1, out _1);
		if (!_0024RCA())
		{
			return;
		}
		int num = _1._0024WbC()._0024cf(m_owner._0024WbC()) - 1;
		if (num >= P3 && P3 > 0)
		{
			num = P3;
		}
		if (num > 0)
		{
			int num2 = num * P1;
			if (num2 >= 10000)
			{
				_1.m_damage = 1;
				return;
			}
			_1.m_damage = (int)(long)(new Fix64(_1.m_damage) * ((Formula.Fix64_10000 - new Fix64(num2)) / Formula.Fix64_10000));
			_1.m_damage = ((_1.m_damage < 1) ? 1 : _1.m_damage);
		}
	}

	public override void _0024rOC(List<BattleGridInfo4Attack> _1, BattleGrid _1, BattleGrid _1)
	{
		if (P2 == 0 || P2 != 1)
		{
			return;
		}
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		foreach (BattleGridInfo4Attack item in _1)
		{
			list.Add(item);
			if (item.m_attackable)
			{
				break;
			}
		}
		_1.Clear();
		_1.AddRange(list);
	}
}
