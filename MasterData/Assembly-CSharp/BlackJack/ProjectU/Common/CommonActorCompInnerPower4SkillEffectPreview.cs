using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPower4SkillEffectPreview : CommonActorCompInnerPower
{
	private readonly int _0024dk;

	public CommonActorCompInnerPower4SkillEffectPreview(ICommonActorCompOwner p1, ICommonActorInnerPowerDataContainer p2, int p3)
		: base(p1, p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
		_0024dk = configDataCharacterInfo.RelationalBasicCharacterId;
	}

	protected override int _0024TpC()
	{
		return _0024dk;
	}
}
