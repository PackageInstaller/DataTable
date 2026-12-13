using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillMetamorphosis : ActorSkillNonNormalAttackBase
{
	[CompilerGenerated]
	private int _0024pO;

	public int Morph
	{
		[CompilerGenerated]
		get
		{
			return _0024pO;
		}
		[CompilerGenerated]
		private set
		{
			_0024pO = value;
		}
	}

	public ActorSkillMetamorphosis(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		Morph = _1.FuncParams.get_Item(0);
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		BattleActorChar battleActorChar = _0024LeA();
		if (battleActorChar != null)
		{
			actionProcessAttackBase._0024mZA(battleActorChar._0024AFC());
			battleActorChar._0024oFC(Morph);
			_0024rdA()._0024qab(battleActorChar, Morph, actionProcessAttackBase.m_id);
		}
	}
}
