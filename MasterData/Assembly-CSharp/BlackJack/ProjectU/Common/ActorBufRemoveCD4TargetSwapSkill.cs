using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4TargetSwapSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4TargetSwapSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (this._0024fU())
		{
			m_owner._0024OdC(_0024fr(), _0024OFC());
		}
	}

	public int _0024OFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024fr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
