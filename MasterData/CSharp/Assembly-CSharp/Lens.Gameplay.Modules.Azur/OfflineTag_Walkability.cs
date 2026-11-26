using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[DisallowMultipleComponent]
public class OfflineTag_Walkability : MonoBehaviour, IOfflineTag
{
	public EWorldItemWalkability walkability;
}
