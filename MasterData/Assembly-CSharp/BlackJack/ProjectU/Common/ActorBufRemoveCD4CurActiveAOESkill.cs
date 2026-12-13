using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufRemoveCD4CurActiveAOESkill : ActorBufDamageStatAfterCastSkill, IActorBufRemoveCD
{
	public ActorBufRemoveCD4CurActiveAOESkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		if (!base._0024jkC())
		{
			return false;
		}
		if (!this._0024EU())
		{
			return false;
		}
		return m_activeSkill._0024ZcA();
	}

	protected override void _0024ikC()
	{
		int num = _0024lkC();
		m_activeSkill._0024ZsC(num);
	}

	private int _0024Lr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024mr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024lkC()
	{
		return Math.Min(m_count * _0024Lr(), _0024mr());
	}
}
