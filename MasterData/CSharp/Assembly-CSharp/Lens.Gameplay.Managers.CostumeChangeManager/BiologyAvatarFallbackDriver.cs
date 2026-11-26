using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[ExecuteAlways]
[DisallowMultipleComponent]
public class BiologyAvatarFallbackDriver : ManualUpdateNativeFallbackDriver<BiologyAvatar>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
