namespace BlackJack.ProjectU.Common;

public class ActorFightState
{
	public int HpPercent;

	public void _0024vYA(BattleActorBase p1)
	{
		HpPercent = p1.GetHpPercent();
	}
}
