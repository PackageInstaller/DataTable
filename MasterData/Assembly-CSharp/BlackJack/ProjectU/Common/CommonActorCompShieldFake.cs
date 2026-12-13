using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompShieldFake : CommonActorCompBase, ICommonActorCompShield, ICommonActorComp, ICommonActorShield
{
	public CommonActorCompShieldFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024xoC()
	{
		return false;
	}

	public int _0024XoC()
	{
		return 0;
	}

	public ConfigDataBattleActorShieldInfo _0024yoC()
	{
		return null;
	}
}
