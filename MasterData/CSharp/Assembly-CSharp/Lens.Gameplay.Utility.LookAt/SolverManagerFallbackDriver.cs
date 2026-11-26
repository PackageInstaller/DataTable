using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Gameplay.Utility.LookAt;

[DisallowMultipleComponent]
public class SolverManagerFallbackDriver : ManualUpdateNativeFallbackDriver<SolverManager>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
