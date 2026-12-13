using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddAnger4CurActiveSkillAfterCastSkill : ActorBufDamageStatAfterCastSkill
{
	public ActorBufAddAnger4CurActiveSkillAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		if (base._0024jkC())
		{
			return m_activeSkill._0024BSC();
		}
		return false;
	}

	protected override void _0024ikC()
	{
		int num = Math.Min(m_count, _0024IJ());
		m_owner._0024YhC(m_activeSkill._0024cSC(), num, true, true);
	}

	private int _0024IJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
