namespace BlackJack.ProjectU.Common;

public class Battle4JiuRuPro : Battle4SinglePlayer
{
	public Battle4JiuRuPro(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	protected override BattleCompActorContainer _0024LDd()
	{
		return new BattleCompActorContainer4JiuRuPro(this);
	}
}
