namespace BlackJack.ProjectU.Common;

public class ActorFightState
{
	public int HpPercent;

	public void _0024ZyA(BattleActorBase _1)
	{
		HpPercent = _1.GetHpPercent();
	}
}
