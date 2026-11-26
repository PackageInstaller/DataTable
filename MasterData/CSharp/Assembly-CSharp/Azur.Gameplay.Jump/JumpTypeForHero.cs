using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Jump;

public abstract class JumpTypeForHero : JumpTypeBase
{
	protected HeroData GetTopFavorHero()
	{
		Dictionary<ulong, HeroData> normalHero = AzurWorld.heroMgr.GetNormalHero();
		if (normalHero == null)
		{
			return null;
		}
		HeroData heroData = null;
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			HeroData value = item.Value;
			if (value == null)
			{
				continue;
			}
			int configId = value.configId;
			uint type = value.type;
			if (configId == 199001 || configId == 199002 || type == 2)
			{
				continue;
			}
			int favorabilityLevel = value.favorabilityLevel;
			int favorabilityExp = value.favorabilityExp;
			if (heroData == null)
			{
				heroData = value;
				continue;
			}
			int favorabilityLevel2 = heroData.favorabilityLevel;
			int favorabilityExp2 = heroData.favorabilityExp;
			if (favorabilityLevel > favorabilityLevel2 || (favorabilityLevel == favorabilityLevel2 && favorabilityExp > favorabilityExp2) || (favorabilityLevel == favorabilityLevel2 && favorabilityExp == favorabilityExp2 && value.guid < heroData.guid))
			{
				heroData = value;
			}
		}
		return heroData;
	}
}
