using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufRemoveCD4CurActiveAOESkill : ActorBufDamageStatAfterCastSkill, IActorBufRemoveCD
{
	public ActorBufRemoveCD4CurActiveAOESkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (!base._0024GlC())
		{
			return false;
		}
		if (!this._0024gU())
		{
			return false;
		}
		return m_activeSkill._0024ECA();
	}

	protected override void _0024FlC()
	{
		int p = _0024IlC();
		m_activeSkill._0024ytC(p);
	}

	private int _0024Mr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024nr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024IlC()
	{
		return Math.Min(m_count * _0024Mr(), _0024nr());
	}
}
