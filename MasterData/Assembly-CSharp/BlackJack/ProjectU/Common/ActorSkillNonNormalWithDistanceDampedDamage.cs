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
	private int _0024ap;

	[CompilerGenerated]
	private int _0024Ap;

	[CompilerGenerated]
	private int _0024bp;

	public int P1
	{
		[CompilerGenerated]
		get
		{
			return _0024ap;
		}
		[CompilerGenerated]
		private set
		{
			_0024ap = value;
		}
	}

	public int P2
	{
		[CompilerGenerated]
		get
		{
			return _0024Ap;
		}
		[CompilerGenerated]
		private set
		{
			_0024Ap = value;
		}
	}

	public int P3
	{
		[CompilerGenerated]
		get
		{
			return _0024bp;
		}
		[CompilerGenerated]
		private set
		{
			_0024bp = value;
		}
	}

	public ActorSkillNonNormalWithDistanceDampedDamage(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		P1 = m_conf.FuncParams.get_Item(0);
		P2 = ((m_conf.FuncParams.Count > 1) ? m_conf.FuncParams.get_Item(1) : 0);
		P3 = ((m_conf.FuncParams.Count > 2) ? m_conf.FuncParams.get_Item(2) : 0);
	}

	public override void _0024CUC(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, out DamageInfo p6, out HealInfo p7)
	{
		base._0024CUC(p1, p2, p3, p4, p5, out p6, out p7);
		if (!_0024uCA())
		{
			return;
		}
		int num = p1._0024oGC()._0024Cf(m_owner._0024oGC()) - 1;
		if (num >= P3 && P3 > 0)
		{
			num = P3;
		}
		if (num > 0)
		{
			int num2 = num * P1;
			if (num2 >= 10000)
			{
				p6.m_damage = 1;
				return;
			}
			p6.m_damage = (int)(long)(new Fix64(p6.m_damage) * ((Formula.Fix64_10000 - new Fix64(num2)) / Formula.Fix64_10000));
			p6.m_damage = ((p6.m_damage < 1) ? 1 : p6.m_damage);
		}
	}

	public override void _0024NuC(List<BattleGridInfo4Attack> p1, BattleGrid p2, BattleGrid p3)
	{
		if (P2 == 0 || P2 != 1)
		{
			return;
		}
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		foreach (BattleGridInfo4Attack item in p1)
		{
			list.Add(item);
			if (item.m_attackable)
			{
				break;
			}
		}
		p1.Clear();
		p1.AddRange(list);
	}
}
