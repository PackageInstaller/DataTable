using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHasActionChanceInGroup : ActorBufActiveCondBase
{
	public ActorBufActiveCondHasActionChanceInGroup(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar._0024LbC())
		{
			return true;
		}
		BattleActorChar master = battleActorChar.Master;
		if (master != null && master._0024LbC())
		{
			return true;
		}
		foreach (BattleActorChar item in _1._0024El()._0024nqC())
		{
			if (item != battleActorChar && item != master && (item.Master == battleActorChar || (master != null && item.Master == master)) && item._0024LbC())
			{
				return true;
			}
		}
		return false;
	}
}
