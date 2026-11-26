using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPAddGameplayTagActionData : EEPEntityGroupActionData
{
	[Tooltip("GameplayTag")]
	[GameplayTag("")]
	public GameplayTag gameplayTag;
}
