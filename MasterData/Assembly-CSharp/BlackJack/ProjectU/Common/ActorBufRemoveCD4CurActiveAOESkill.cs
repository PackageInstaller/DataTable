using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufRemoveCD4CurActiveAOESkill : ActorBufDamageStatAfterCastSkill, IActorBufRemoveCD
{
	public ActorBufRemoveCD4CurActiveAOESkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (!base._0024MFC())
		{
			return false;
		}
		if (!this._0024fU())
		{
			return false;
		}
		return m_activeSkill._0024cCA();
	}

	protected override void _0024LFC()
	{
		int num = _0024OFC();
		m_activeSkill._0024CoC(num);
	}

	private int _0024mr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Mr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024OFC()
	{
		return Math.Min(m_count * _0024mr(), _0024Mr());
	}
}
