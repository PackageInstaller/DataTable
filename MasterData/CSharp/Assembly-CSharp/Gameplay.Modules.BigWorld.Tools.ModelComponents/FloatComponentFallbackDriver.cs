using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Tools.ModelComponents;

[DisallowMultipleComponent]
public class FloatComponentFallbackDriver : ManualUpdateNativeFallbackDriver<FloatComponent>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
