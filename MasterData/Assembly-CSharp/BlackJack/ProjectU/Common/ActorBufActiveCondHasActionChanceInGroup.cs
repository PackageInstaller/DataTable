using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHasActionChanceInGroup : ActorBufActiveCondBase
{
	public ActorBufActiveCondHasActionChanceInGroup(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar._0024dGC())
		{
			return true;
		}
		BattleActorChar master = battleActorChar.Master;
		if (master != null && master._0024dGC())
		{
			return true;
		}
		foreach (BattleActorChar item in p1._0024El()._0024qVC())
		{
			if (item != battleActorChar && item != master && (item.Master == battleActorChar || (master != null && item.Master == master)) && item._0024dGC())
			{
				return true;
			}
		}
		return false;
	}
}
