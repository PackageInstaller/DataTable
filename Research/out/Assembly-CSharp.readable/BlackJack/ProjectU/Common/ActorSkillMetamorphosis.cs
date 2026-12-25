using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillMetamorphosis : ActorSkillNonNormalAttackBase
{
	[CompilerGenerated]
	private int _0024XO;

	public int Morph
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

	public ActorSkillMetamorphosis(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		Morph = p1.FuncParams.get_Item(0);
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		BattleActorChar battleActorChar = _0024qeA();
		if (battleActorChar != null)
		{
			actionProcessAttackBase._0024Qab(battleActorChar._0024wgC());
			battleActorChar._0024JGC(Morph);
			_0024wdA()._0024UAb(battleActorChar, Morph, actionProcessAttackBase.m_id);
		}
	}
}
