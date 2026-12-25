using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamagePropertiesProvider : CommonPropertiesProvider
{
	public void _0024Bcb(ConfigDataTearlessGateDamageInfo p1)
	{
		_0024UBb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_TearlessGateDamageCount,
			Value = p1.Count
		});
		if (p1.Probability > 0)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = PropertiesId.PropertiesId_TearlessGateDamageProbability,
				Value = p1.Probability
			});
		}
		if (p1.Critical > 0)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = PropertiesId.PropertiesId_TearlessGateDamageCritical,
				Value = p1.Critical
			});
		}
		if (p1.CriticalDamageMultiplier > 0)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = PropertiesId.PropertiesId_TearlessGateCriticalDamageMultiplierAdd_NC,
				Value = p1.CriticalDamageMultiplier
			});
		}
		_0024uBb();
	}
}
