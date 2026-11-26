using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldAbility;

public struct AbilityTagSettingData
{
	public List<GameplayTag> CancelTags;

	public List<GameplayTag> BlockedTags;

	public List<GameplayTag> OwnedTags;

	public List<CommonActionDataBase> ActionList;
}
