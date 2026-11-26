using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
[DisallowMultipleComponent]
public class LSafeLayoutFallbackDriver : ManualUpdateNativeFallbackDriver<LSafeLayout>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
