using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithLineDampedDamage : ActorSkillNonNormalWithLinerChange
{
	[CompilerGenerated]
	private int _0024Bp;

	public int P1
	{
		[CompilerGenerated]
		get
		{
			return _0024Bp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Bp = value;
		}
	}

	public ActorSkillNonNormalWithLineDampedDamage(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		P1 = m_conf.FuncParams.get_Item(0);
	}

	public override void _0024CUC(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, out DamageInfo p6, out HealInfo p7)
	{
		base._0024CUC(p1, p2, p3, p4, p5, out p6, out p7);
		if (!_0024uCA())
		{
			return;
		}
		int value = 0;
		if (m_actorId2Mult.TryGetValue(p1._0024wgC(), out value))
		{
			int num = value * P1;
			if (num >= 10000)
			{
				p6.m_damage = 0;
			}
			else
			{
				p6.m_damage = (int)(long)(new Fix64(p6.m_damage) * ((Formula.Fix64_10000 - new Fix64(num)) / Formula.Fix64_10000));
			}
		}
	}
}
