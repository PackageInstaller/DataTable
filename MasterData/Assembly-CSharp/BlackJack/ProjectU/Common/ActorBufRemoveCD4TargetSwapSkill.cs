using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4TargetSwapSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4TargetSwapSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (this._0024EU())
		{
			m_owner._0024kHC(_0024Er(), _0024lkC());
		}
	}

	public int _0024lkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Er()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
