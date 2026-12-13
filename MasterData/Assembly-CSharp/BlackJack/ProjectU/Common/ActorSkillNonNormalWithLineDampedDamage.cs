using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithLineDampedDamage : ActorSkillNonNormalWithLinerChange
{
	[CompilerGenerated]
	private int _0024YO;

	public int P1
	{
		[CompilerGenerated]
		get
		{
			return _0024YO;
		}
		[CompilerGenerated]
		private set
		{
			_0024YO = value;
		}
	}

	public ActorSkillNonNormalWithLineDampedDamage(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		P1 = m_conf.FuncParams.get_Item(0);
	}

	public override void _0024gpC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, out DamageInfo _1, out HealInfo _1)
	{
		base._0024gpC(_1, _1, _1, _1, _1, out _1, out _1);
		if (!_0024RCA())
		{
			return;
		}
		int value = 0;
		if (m_actorId2Mult.TryGetValue(_1._0024EbC(), out value))
		{
			int num = value * P1;
			if (num >= 10000)
			{
				_1.m_damage = 0;
			}
			else
			{
				_1.m_damage = (int)(long)(new Fix64(_1.m_damage) * ((Formula.Fix64_10000 - new Fix64(num)) / Formula.Fix64_10000));
			}
		}
	}
}
