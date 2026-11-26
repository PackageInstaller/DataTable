using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageHeroFavorabilityLevelUpOptions : UIOptions
{
	public List<HeroFavorLevelUpInfo> heroList = new List<HeroFavorLevelUpInfo>();

	public override void OnReset()
	{
		base.OnReset();
		heroList?.Clear();
	}
}
