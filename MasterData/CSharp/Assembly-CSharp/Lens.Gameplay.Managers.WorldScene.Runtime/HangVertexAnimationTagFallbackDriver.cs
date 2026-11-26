using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Runtime;

[ExecuteAlways]
[DisallowMultipleComponent]
public class HangVertexAnimationTagFallbackDriver : ManualUpdateNativeFallbackDriver<HangVertexAnimationTag>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
