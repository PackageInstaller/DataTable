using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPowerFakeForSixSkillPoint : CommonActorCompInnerPowerFake
{
	private readonly ICommonActorInnerPowerDataContainer _0024Ck;

	public CommonActorCompInnerPowerFakeForSixSkillPoint(ICommonActorCompOwner p1, ICommonActorInnerPowerDataContainer p2)
		: base(p1)
	{
		_0024Ck = p2;
	}

	public override bool _0024vKC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		return _0024Ck._0024OSC() >= configDataConfigableConstInt;
	}
}
