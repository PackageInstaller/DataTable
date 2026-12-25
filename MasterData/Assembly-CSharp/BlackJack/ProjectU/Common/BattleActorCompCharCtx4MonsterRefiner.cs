using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCharCtx4MonsterRefiner : BattleActorCompCharCtx
{
	public BattleActorCompCharCtx4MonsterRefiner(IBattleActorCharCompOwner p1, ConfigDataCharacterInfo p2)
		: base(p1, p2)
	{
	}

	public override bool _0024yPC()
	{
		return true;
	}
}
