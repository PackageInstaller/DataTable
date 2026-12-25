using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompShieldFake : CommonActorCompBase, ICommonActorCompShield, ICommonActorComp, ICommonActorShield
{
	public CommonActorCompShieldFake(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024VpC()
	{
		return false;
	}

	public int _0024wpC()
	{
		return 0;
	}

	public ConfigDataBattleActorShieldInfo _0024WpC()
	{
		return null;
	}
}
