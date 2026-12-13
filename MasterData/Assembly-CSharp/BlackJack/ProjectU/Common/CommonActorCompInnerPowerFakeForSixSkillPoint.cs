using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPowerFakeForSixSkillPoint : CommonActorCompInnerPowerFake
{
	private readonly ICommonActorInnerPowerDataContainer _0024ck;

	public CommonActorCompInnerPowerFakeForSixSkillPoint(ICommonActorCompOwner _1, ICommonActorInnerPowerDataContainer _1)
		: base(_1)
	{
		_0024ck = _1;
	}

	public override bool _0024bFC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		return _0024ck._0024tnC() >= configDataConfigableConstInt;
	}
}
