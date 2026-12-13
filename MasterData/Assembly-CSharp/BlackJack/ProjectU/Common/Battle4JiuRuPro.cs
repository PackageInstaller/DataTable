namespace BlackJack.ProjectU.Common;

public class Battle4JiuRuPro : Battle4SinglePlayer
{
	public Battle4JiuRuPro(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	protected override BattleCompActorContainer _0024JCd()
	{
		return new BattleCompActorContainer4JiuRuPro(this);
	}
}
