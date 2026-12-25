using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddAnger4CurActiveSkillAfterCastSkill : ActorBufDamageStatAfterCastSkill
{
	public ActorBufAddAnger4CurActiveSkillAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (base._0024GlC())
		{
			return m_activeSkill._0024aTC();
		}
		return false;
	}

	protected override void _0024FlC()
	{
		int p = Math.Min(m_count, _0024IJ());
		m_owner._0024UiC(m_activeSkill._0024ATC(), p, p3: true, p4: true);
	}

	private int _0024IJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
