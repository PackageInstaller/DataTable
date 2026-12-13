using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4CurActiveSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4CurActiveSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		if (!this._0024EU())
		{
			return false;
		}
		return m_owner._0024kgC().ActiveSkill?._0024ZcA() ?? false;
	}

	protected override void _0024ikC()
	{
		m_owner._0024kgC().ActiveSkill?._0024ZsC(_0024lkC());
	}

	public int _0024lkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
