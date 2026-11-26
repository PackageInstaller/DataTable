using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using UnityEngine;

[ExecuteInEditMode]
[ControlExecuteInEditor]
[DisallowMultipleComponent]
public class KiboExpressionFallbackDriver : ManualUpdateNativeFallbackDriver<KiboExpression>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
