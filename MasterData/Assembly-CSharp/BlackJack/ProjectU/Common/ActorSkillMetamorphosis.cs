using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillMetamorphosis : ActorSkillNonNormalAttackBase
{
	[CompilerGenerated]
	private int _0024UO;

	public int Morph
	{
		[CompilerGenerated]
		get
		{
			return _0024UO;
		}
		[CompilerGenerated]
		private set
		{
			_0024UO = value;
		}
	}

	public ActorSkillMetamorphosis(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		Morph = _1.FuncParams.get_Item(0);
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		BattleActorChar battleActorChar = _0024NeA();
		if (battleActorChar != null)
		{
			actionProcessAttackBase._0024KZA(battleActorChar._0024EbC());
			battleActorChar._0024sbC(Morph);
			_0024TdA()._0024Oab(battleActorChar, Morph, actionProcessAttackBase.m_id);
		}
	}
}
