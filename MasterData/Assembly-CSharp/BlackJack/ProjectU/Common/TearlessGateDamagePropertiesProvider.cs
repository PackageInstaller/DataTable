using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamagePropertiesProvider : CommonPropertiesProvider
{
	public void _0024vbb(ConfigDataTearlessGateDamageInfo _1)
	{
		_0024obb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_TearlessGateDamageCount,
			Value = _1.Count
		});
		if (_1.Probability > 0)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = PropertiesId.PropertiesId_TearlessGateDamageProbability,
				Value = _1.Probability
			});
		}
		if (_1.Critical > 0)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = PropertiesId.PropertiesId_TearlessGateDamageCritical,
				Value = _1.Critical
			});
		}
		if (_1.CriticalDamageMultiplier > 0)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplierAdd_NC,
				Value = _1.CriticalDamageMultiplier
			});
		}
		_0024Nbb();
	}
}
