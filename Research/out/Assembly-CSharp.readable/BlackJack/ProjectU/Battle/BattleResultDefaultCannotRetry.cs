namespace BlackJack.ProjectU.Battle;

public class BattleResultDefaultCannotRetry : BattleResultLocal
{
	protected override int sectionId => 0;

	protected override bool canRetry => false;
}
