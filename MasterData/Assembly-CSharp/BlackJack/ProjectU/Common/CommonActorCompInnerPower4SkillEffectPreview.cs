using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPower4SkillEffectPreview : CommonActorCompInnerPower
{
	private readonly int _0024Ck;

	public CommonActorCompInnerPower4SkillEffectPreview(ICommonActorCompOwner _1, ICommonActorInnerPowerDataContainer _1, int _1)
		: base(_1, _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		_0024Ck = configDataCharacterInfo.RelationalBasicCharacterId;
	}

	protected override int _0024voC()
	{
		return _0024Ck;
	}
}
