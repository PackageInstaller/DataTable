using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(SortingGroup))]
[DisallowMultipleComponent]
public class LSortingOrderFromCanvasFallbackDriver : ManualUpdateNativeFallbackDriver<LSortingOrderFromCanvas>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
